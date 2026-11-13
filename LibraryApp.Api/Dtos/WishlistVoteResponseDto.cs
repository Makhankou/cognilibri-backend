namespace LibraryApp.Api.Dtos
{
    public record WishlistVoteResponseDto
    (
        int WishlistRequestId,
        int VoteCount,
        bool HasVoted
    );
}
