using LibraryApp.Api.Dtos;

namespace LibraryApp.Api.Services
{
    public interface IBookCommentService
    {
        Task<ServiceResult<PagedResultDto<BookCommentDto>>> GetForBookAsync(
            int bookId,
            int page,
            int pageSize,
            string sort,
            CancellationToken cancellationToken);
    }
}
