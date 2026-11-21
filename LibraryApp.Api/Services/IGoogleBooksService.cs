using LibraryApp.Api.Dtos;

namespace LibraryApp.Api.Services
{
    public interface IGoogleBooksService
    {
        Task<BookExternalDetailsDto?> FindByIsbnAsync(string isbn, CancellationToken ct = default);
    }
}
