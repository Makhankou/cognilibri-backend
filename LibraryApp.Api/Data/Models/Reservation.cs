namespace LibraryApp.Api.Data.Models
{
    // One copy recorded against one user, from Confirm reservation in the
    // Check out modal (PSF2F-73).
    public class Reservation
    {
        public int Id { get; set; }
        public int BookItemId { get; set; }
        public BookItem BookItem { get; set; } = null!;
        // The Entra object id of the user who reserved it.
        public string UserId { get; set; } = string.Empty;
        public DateTimeOffset ReservedAt { get; set; }
        public DateOnly PlannedReturnDate { get; set; }
        // Null while the copy is out. Set by the return flow (a later ticket);
        // until then the copy can't be reserved again.
        public DateTimeOffset? ReturnedAt { get; set; }
    }
}
