namespace LibraryApp.Api.Dtos
{
    public record WishlistItemDto(
        int Id,
        string Title,
        string Authors,
        string? CoverUrl,
        int VoteCount,
        bool HasVoted,
        DateTimeOffset RequestedAt);
}
