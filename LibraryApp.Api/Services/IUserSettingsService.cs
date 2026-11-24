using LibraryApp.Api.Dtos;
using LibraryApp.Api.Requests;
using LibraryApp.Api.Services;

namespace LibraryApp.Api.Services
{
    public interface IUserSettingsService
    {
        Task<ServiceResult<UserSettingsDto>> GetByUserIdAsync(string userId, CancellationToken cancellationToken);
        Task<ServiceResult<UserSettingsDto>> SaveAsync(string userId, SaveUserSettingsRequest request, CancellationToken cancellationToken);
        Task<OfficeDto?> GetOfficeAsync(string userId, CancellationToken cancellationToken);
    }
}
