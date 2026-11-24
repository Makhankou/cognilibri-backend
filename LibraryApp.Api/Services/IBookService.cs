using LibraryApp.Api.Dtos;
using LibraryApp.Api.Requests;
using LibraryApp.Api.Services;

namespace LibraryApp.Api.Services
{
    public interface IBookService
    {
        Task<ServiceResult<PagedResultDto<BookCatalogDto>>> GetCatalogAsync(
            int? categoryId,
            string? search,
            int page,
            int pageSize,
            CancellationToken cancellationToken);

        Task<ServiceResult<BookDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<ServiceResult<BookItemDto>> GetItemAsync(
            int bookId,
            int itemId,
            string userId,
            CancellationToken cancellationToken);

        Task<ServiceResult<BookDetailsDto>> CreateAsync(
            CreateBookRequest request,
            string userId,
            CancellationToken cancellationToken);

        Task<ServiceResult<BookCoverDto>> GetCoverAsync(int bookId, CancellationToken cancellationToken);

        Task<ServiceResult<BookItemLocatorDto>> FindItemByCodeAsync(string code, CancellationToken cancellationToken);

        Task<ServiceResult<BookExternalDetailsDto?>> GetExternalBook(string isbn, CancellationToken cancellationToken);
    }
}
