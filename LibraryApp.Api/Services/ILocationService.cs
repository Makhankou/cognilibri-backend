using LibraryApp.Api.Dtos;
using LibraryApp.Api.Requests;
using LibraryApp.Api.Services;

namespace LibraryApp.Api.Services
{
    public interface ILocationService
    {
        Task<List<LocationDto>> GetAllAsync(CancellationToken cancellationToken);

        Task<ServiceResult<LocationDto>> CreateAsync(CreateLocationRequest request, CancellationToken cancellationToken);

        Task<ServiceResult<LocationDto>> UpdateAsync(int id, UpdateLocationRequest request, CancellationToken cancellationToken);

        Task<ServiceResult> DeactivateAsync(int id, CancellationToken cancellationToken);
    }
}
