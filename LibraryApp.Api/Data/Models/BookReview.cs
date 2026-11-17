namespace LibraryApp.Api.Data.Models
{
    // One row per piece of feedback on a book. Two kinds:
    // - Check-in review: ReservationId is set; it has a rating and/or a comment.
    //   One per reservation, so a book borrowed twice can be reviewed twice.
    // - Posted comment (PSF2F-96): ReservationId is null, Rating is null, Comment is set.
    //   Posted from the book or book item page, without borrowing.
    public class BookReview
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        // Null for a posted comment.
        public int? ReservationId { get; set; }
        public Reservation? Reservation { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? AuthorName { get; set; }
        // 1-5. Only check-in reviews can have one (see CK_BookReviews_RatingNeedsReservation).
        public int? Rating { get; set; }
        public string? Comment { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
