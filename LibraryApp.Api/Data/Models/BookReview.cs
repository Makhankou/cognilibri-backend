namespace LibraryApp.Api.Data.Models
{
    // A rating and/or review left when checking a book in. One per reservation,
    // so a book borrowed twice can be reviewed twice.
    public class BookReview
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; } = null!;
        public string UserId { get; set; } = string.Empty;
        // The reviewer's display name from the token at check-in. Null on reviews
        // written before names were saved.
        public string? AuthorName { get; set; }
        // 1-5, or null when only a comment was left.
        public int? Rating { get; set; }
        public string? Comment { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
