namespace LibraryApp.Api.Data.Models
{
    // An uploaded cover image. Kept out of the Books table so book queries
    // never load the image bytes.
    public class BookCover
    {
        public int BookId { get; set; }
        public byte[] Content { get; set; } = [];
        public string ContentType { get; set; } = string.Empty;
    }
}
