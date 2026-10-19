namespace LibraryApp.Api.Data.Models
{
    // One physical copy of a book, kept at one location. Copy counts are
    // always counted from these rows, never stored.
    public class BookItem
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public int LocationId { get; set; }
        public Location Location { get; set; } = null!;
    }
}
