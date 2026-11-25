
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Options;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Text.Json.Serialization;


namespace LibraryApp.Api.Services
{
    public class GoogleBooksService : IBookLookupService
    {
        private readonly HttpClient _http;
        private readonly GoogleBooksOptions _options;
        private readonly ILogger<GoogleBooksService> _logger;
        private static readonly string[] FullDateFormats = ["yyyy-MM-dd", "MMMM d, yyyy", "MMM d, yyyy", "yyyy"];

        private const int MaxCoverBytes = 2 * 1024 * 1024;
        private static readonly string[] CoverTypes = ["image/jpeg", "image/png", "image/webp"];

        public GoogleBooksService(HttpClient http, IOptions<GoogleBooksOptions> options, ILogger<GoogleBooksService> logger)
        {
            _http = http;
            _options = options.Value;
            _logger = logger;
        }

        private static DateOnly? ToFullDate(string? text)
        {
            if (DateOnly.TryParseExact(
                text?.Trim(), FullDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                return date;
            }

            return null;
        }

        public async Task<ServiceResult<BookLookupDto>> LookupAsync(string isbn, CancellationToken ct = default)
        {
            //var normalized = Normalize(isbn);

            var url = $"volumes?q={Uri.EscapeDataString("isbn:" + isbn)}";
            if (!string.IsNullOrWhiteSpace(_options.ApiKey))
                url += $"&key={Uri.EscapeDataString(_options.ApiKey.Trim())}";

            GoogleBooksResponse? payload;
            try
            {
                using var response = await _http.GetAsync(url, ct);

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync(ct);
                    _logger.LogError("Google Books returned {Status} for ISBN {Isbn}: {Body}",
                        (int)response.StatusCode, isbn, body);
                    throw new Exception(
                        $"Google Books API error {(int)response.StatusCode}");
                }

                payload = await response.Content.ReadFromJsonAsync<GoogleBooksResponse>(cancellationToken: ct);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception(
                    $"Failed to call Google Books API for ISBN {isbn}", ex);
            }

            var volume = payload?.Items?.FirstOrDefault()?.VolumeInfo;
            if (payload is null || payload.TotalItems == 0 || volume is null)
                return null;

            return ServiceResult<BookLookupDto>.Success(new BookLookupDto(
               volume.Title ?? volume.Subtitle ?? string.Empty,
               volume.Authors,
                volume.Description,
                volume.PageCount,
               ToFullDate(volume.PublishedDate),
               volume.Publisher,
               volume.Language,
               null,
               await GetCoverAsync(volume.ImageLinks?.Thumbnail, ct)));

        }

        // Returned as a data URL, the format CreateBookRequest.Cover takes. A cover
        // that can't be downloaded is left out, so the other details still arrive.
        private async Task<string?> GetCoverAsync(string? url, CancellationToken ct)
        {
            if (url is null)
            {
                return null;
            }

            // Google returns http:// thumbnail links; the same image is served over https.
            var httpsUrl = url.Replace("http://", "https://");

            try
            {
                using var response = await _http.GetAsync(httpsUrl, HttpCompletionOption.ResponseHeadersRead, ct);
                var contentType = response.Content.Headers.ContentType?.MediaType;

                if (!response.IsSuccessStatusCode
                    || !CoverTypes.Contains(contentType)
                    || response.Content.Headers.ContentLength > MaxCoverBytes)
                {
                    return null;
                }

                var content = await response.Content.ReadAsByteArrayAsync(ct);

                return content.Length <= MaxCoverBytes
                    ? $"data:{contentType};base64,{Convert.ToBase64String(content)}"
                    : null;
            }
            catch (Exception ex) when (ex is HttpRequestException
                || (ex is TaskCanceledException && !ct.IsCancellationRequested))
            {
                _logger.LogWarning(ex, "Google Books cover download from {Url} failed.", httpsUrl);

                return null;
            }
        }


    }

    internal sealed class GoogleBooksResponse
    {
        [JsonPropertyName("totalItems")] public int TotalItems { get; set; }
        [JsonPropertyName("items")] public List<Item>? Items { get; set; }

        internal sealed class Item
        {
            [JsonPropertyName("id")] public string? Id { get; set; }
            [JsonPropertyName("volumeInfo")] public VolumeInfo? VolumeInfo { get; set; }
        }

        internal sealed class VolumeInfo
        {
            [JsonPropertyName("title")] public string? Title { get; set; }
            [JsonPropertyName("subtitle")] public string? Subtitle { get; set; }
            [JsonPropertyName("authors")] public List<string>? Authors { get; set; }
            [JsonPropertyName("publisher")] public string? Publisher { get; set; }
            [JsonPropertyName("publishedDate")] public string? PublishedDate { get; set; }
            [JsonPropertyName("description")] public string? Description { get; set; }
            [JsonPropertyName("pageCount")] public int? PageCount { get; set; }
            [JsonPropertyName("categories")] public List<string>? Categories { get; set; }
            [JsonPropertyName("language")] public string? Language { get; set; }
            [JsonPropertyName("imageLinks")] public ImageLinks? ImageLinks { get; set; }
        }

        internal sealed class ImageLinks
        {
            [JsonPropertyName("thumbnail")] public string? Thumbnail { get; set; }
        }
    }
}
