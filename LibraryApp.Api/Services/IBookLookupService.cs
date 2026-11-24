using LibraryApp.Api.Dtos;

namespace LibraryApp.Api.Services
{
    public interface IBookLookupService
    {
        Task<ServiceResult<BookLookupDto>> LookupAsync(string isbn, CancellationToken cancellationToken);
    }
}
