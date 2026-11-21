using LibraryApp.Api.Dtos;
using LibraryApp.Api.Options;
using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;


namespace LibraryApp.Api.Services
{
    public class GoogleBooksService : IGoogleBooksService
    {
        private readonly HttpClient _http;
        private readonly GoogleBooksOptions _options;
        private readonly ILogger<GoogleBooksService> _logger;

        public GoogleBooksService(HttpClient http, IOptions<GoogleBooksOptions> options, ILogger<GoogleBooksService> logger)
        {
            _http = http;
            _options = options.Value;
            _logger = logger;
        }


        public async Task<BookExternalDetailsDto?> FindByIsbnAsync(string isbn, CancellationToken ct = default)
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

            return new BookExternalDetailsDto
            {
                Isbn = isbn,
                Author = volume.Authors != null ? string.Join(", ", volume.Authors) : string.Empty,
                CoverUrl = volume.ImageLinks?.Thumbnail,
                Description = volume.Description,
                EditionLanguage = volume.Language,
                PageCount = volume.PageCount,
                Publisher = volume.Publisher,
                Title = volume.Title ?? volume.Subtitle ?? string.Empty
            };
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
