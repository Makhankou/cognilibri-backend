using LibraryApp.Api.Dtos;

namespace LibraryApp.Api.Services
{
    public interface IWishlistVoteService
    {
        Task<WishlistVoteResponseDto> ToggleVoteAsync(int wishlistRequestId, string userId, CancellationToken ct = default);
    }
}
