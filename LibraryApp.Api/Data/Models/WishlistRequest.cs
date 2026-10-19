namespace LibraryApp.Api.Data.Models
{
    public class WishlistRequest
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public string? Isbn { get; set; }

        public string? CoverUrl { get; set; }

        public WishlistRequestStatus Status { get; set; } = WishlistRequestStatus.Open;

        public DateTimeOffset RequestedAt { get; set; }

        public string RequestedByUserId { get; set; } = string.Empty;

        public ICollection<WishlistVote> Votes { get; set; } = new List<WishlistVote>();
    }
}
