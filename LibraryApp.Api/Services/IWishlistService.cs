using LibraryApp.Api.Dtos;

namespace LibraryApp.Api.Services
{
    public interface IWishlistService
    {
        Task<ServiceResult<PagedResultDto<WishlistItemDto>>> GetWishlistAsync(
            string userId,
            int page,
            int pageSize,
            string sort,
            CancellationToken cancellationToken);
    }
}
