using LibraryApp.Api.Dtos;
using LibraryApp.Api.Requests;
using LibraryApp.Api.Services;

namespace LibraryApp.Api.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllAsync(CancellationToken cancellationToken);

        Task<ServiceResult<CategoryDto>> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken);

        Task<ServiceResult<CategoryDto>> UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken cancellationToken);

        Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
