namespace LibraryApp.Api.Options
{
    public class GoogleBooksOptions
    {
        public string BaseUrl { get; set; } = "https://www.googleapis.com/books/v1/";
        public string? ApiKey { get; set; }
    }
}
