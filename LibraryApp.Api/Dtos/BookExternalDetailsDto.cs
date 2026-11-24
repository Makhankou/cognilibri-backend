namespace LibraryApp.Api.Dtos
{
    public class BookExternalDetailsDto
    {
        public required string Isbn { get; set; }
        public required string Title { get; set; }
        public required string Author { get; set; }
        public string? CoverUrl { get; set; }
        public string? Description { get; set; }
        public string? EditionLanguage { get; set; }
        public int? PageCount { get; set; }
        public string? Publisher { get; set; }
        public DateTime? PublicationDate { get; set; }

    }
}
