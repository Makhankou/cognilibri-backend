using System.Globalization;
using System.Text.Json;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Extensions;
using LibraryApp.Api.Helpers;
using Microsoft.Extensions.Options;
using LibraryApp.Api.Options;

namespace LibraryApp.Api.Services
{
    // Finds book details for an ISBN in Open Library (spike PSF2F-56: no API key,
    // found every test book, unlike Google Books). Open Library is edited by anyone,
    // so a value is only returned when it's clean; the librarian fills in the rest.
    public class BookLookupService : IBookLookupService
    {
        private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(10);

        // Same as CreateBookRequest.Description.
        private const int MaxDescriptionLength = 4000;

        // Same as BookService.ParseCover, so a found cover is accepted on register.
        private const int MaxCoverBytes = 2 * 1024 * 1024;
        private static readonly string[] CoverTypes = ["image/jpeg", "image/png", "image/webp"];

        // Only full dates: "2007", "July 2008" or "07/01/2015" (1 July or 7 January?)
        // would put a made-up day into the form.
        private static readonly string[] FullDateFormats = ["yyyy-MM-dd", "MMMM d, yyyy", "MMM d, yyyy"];

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };

        private readonly HttpClient _http;
        private readonly ILogger<BookLookupService> _logger;

        public BookLookupService(HttpClient http, IOptions<OpenLibraryOptions> openLibrary, ILogger<BookLookupService> logger)
        {
            _http = http;
            _http.BaseAddress = new Uri(openLibrary.Value.BaseUrl);
            _http.Timeout = RequestTimeout;
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("LibraryApp");
            _logger = logger;
        }

        public async Task<ServiceResult<BookLookupDto>> LookupAsync(string isbn, CancellationToken cancellationToken)
        {
            var normalizedIsbn = Isbn.Normalize(isbn);
            if (normalizedIsbn is null)
            {
                return Fail(ServiceErrorType.Validation, "Invalid ISBN", "Enter a valid ISBN-10 or ISBN-13.");
            }

            try
            {
                return await FindAsync(normalizedIsbn, cancellationToken);
            }
            catch (Exception ex) when (IsOpenLibraryFailure(ex, cancellationToken))
            {
                _logger.LogWarning(ex, "Open Library lookup for ISBN {Isbn} failed.", normalizedIsbn);

                return Fail(
                    ServiceErrorType.Unavailable,
                    "Book lookup unavailable",
                    "Book lookup is unavailable right now. Fill in the details by hand.");
            }
        }

        // Open Library didn't answer, or timed out (a cancelled request from the caller doesn't count).
        private static bool IsOpenLibraryFailure(Exception ex, CancellationToken cancellationToken)
        {
            return ex is HttpRequestException
                || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested);
        }

        // Authors' names come only from the "data" view; format, language and
        // description only from the edition record, or the description from the
        // work, which all editions share.
        private async Task<ServiceResult<BookLookupDto>> FindAsync(string isbn, CancellationToken cancellationToken)
        {
            var found = await _http.GetFromJsonAsync<Dictionary<string, BookData>>(
                $"api/books?bibkeys=ISBN:{isbn}&jscmd=data&format=json", JsonOptions, cancellationToken);

            if (found is null || !found.TryGetValue($"ISBN:{isbn}", out var book) || book.Key is null)
            {
                return Fail(
                    ServiceErrorType.NotFound,
                    "Book not found",
                    "We couldn't find this ISBN. Fill in the details by hand.");
            }

            var edition = await _http.GetFromJsonAsync<Edition>($"{book.Key}.json", JsonOptions, cancellationToken);
            var description = ReadText(edition?.Description);

            var workKey = edition?.Works?.FirstOrDefault()?.Key;
            if (description is null && workKey is not null)
            {
                var work = await _http.GetFromJsonAsync<Work>($"{workKey}.json", JsonOptions, cancellationToken);
                description = ReadText(work?.Description);
            }

            return ServiceResult<BookLookupDto>.Success(new BookLookupDto(
                book.Title,
                book.Authors?.Select(a => a.Name).OfType<string>().Where(n => !string.IsNullOrWhiteSpace(n)).ToList() ?? [],
                ToDescription(description),
                book.NumberOfPages,
                ToFullDate(book.PublishDate),
                book.Publishers?.FirstOrDefault()?.Name,
                ToLanguageName(edition?.Languages?.FirstOrDefault()?.Key),
                ToFormat(edition?.PhysicalFormat),
                await GetCoverAsync(book.Cover?.Large, cancellationToken)));
        }

        // Returned as a data URL, the format CreateBookRequest.Cover takes. A cover
        // that can't be downloaded is left out, so the other details still arrive.
        private async Task<string?> GetCoverAsync(string? url, CancellationToken cancellationToken)
        {
            if (url is null)
            {
                return null;
            }

            try
            {
                using var response = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                var contentType = response.Content.Headers.ContentType?.MediaType;

                if (!response.IsSuccessStatusCode
                    || !CoverTypes.Contains(contentType)
                    || response.Content.Headers.ContentLength > MaxCoverBytes)
                {
                    return null;
                }

                var content = await response.Content.ReadAsByteArrayAsync(cancellationToken);

                return content.Length <= MaxCoverBytes
                    ? $"data:{contentType};base64,{Convert.ToBase64String(content)}"
                    : null;
            }
            catch (Exception ex) when (IsOpenLibraryFailure(ex, cancellationToken))
            {
                _logger.LogWarning(ex, "Open Library cover download from {Url} failed.", url);

                return null;
            }
        }

        // A text field is either a plain string or { "type": "/type/text", "value": "..." }.
        private static string? ReadText(JsonElement? text)
        {
            return text?.ValueKind switch
            {
                JsonValueKind.String => text.Value.GetString(),
                JsonValueKind.Object when text.Value.TryGetProperty("value", out var value)
                    && value.ValueKind == JsonValueKind.String => value.GetString(),
                _ => null
            };
        }

        private static string? ToDescription(string? text)
        {
            var plain = text.ToPlainText();

            return plain is not null && plain.Length > MaxDescriptionLength
                ? plain[..MaxDescriptionLength].TrimEnd()
                : plain;
        }

        private static DateOnly? ToFullDate(string? text)
        {
            return DateOnly.TryParseExact(
                text?.Trim(), FullDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                ? date
                : null;
        }

        // "/languages/eng" → "English". Open Library uses ISO 639-2 codes.
        private static string? ToLanguageName(string? key)
        {
            var code = key?.Split('/').Last();

            return code is null
                ? null
                : CultureInfo.GetCultures(CultureTypes.NeutralCultures)
                    .FirstOrDefault(c => c.ThreeLetterISOLanguageName == code)?.EnglishName;
        }

        // Free text such as "paperback", "Hardcover" or "Taschenbuch": only the clear ones.
        private static BookFormat? ToFormat(string? text)
        {
            return text?.Trim().ToLowerInvariant() switch
            {
                "paperback" => BookFormat.Paperback,
                "hardcover" => BookFormat.Hardcover,
                _ => null
            };
        }

        private static ServiceResult<BookLookupDto> Fail(ServiceErrorType type, string title, string detail)
        {
            return ServiceResult<BookLookupDto>.Failure(new ServiceError(type, title, detail));
        }

        // The parts of Open Library's responses that are used.
        private sealed record BookData(
            string? Key,
            string? Title,
            List<NamedItem>? Authors,
            List<NamedItem>? Publishers,
            int? NumberOfPages,
            string? PublishDate,
            CoverLinks? Cover);

        private sealed record NamedItem(string? Name);

        private sealed record CoverLinks(string? Large);

        private sealed record Edition(
            string? PhysicalFormat,
            List<KeyedItem>? Languages,
            JsonElement? Description,
            List<KeyedItem>? Works);

        private sealed record Work(JsonElement? Description);

        private sealed record KeyedItem(string? Key);
    }
}
