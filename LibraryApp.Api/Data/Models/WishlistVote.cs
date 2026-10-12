namespace LibraryApp.Api.Data.Models
{
    public class WishlistVote
    {
        public int Id { get; set; }
        public int WishlistRequestId { get; set; }
        public WishlistRequest WishlistRequest { get; set; } = null!;
        public string UserId { get; set; } = string.Empty;
        public DateTimeOffset VotedAt { get; set; }
    }
}
