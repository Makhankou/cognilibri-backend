using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Requests;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Api.Services
{
    public class UserSettingsService : IUserSettingsService
    {
        private const int DefaultLocationId = 1; // ref: 1 - Vilnius, 2 - Kaunas, 3 - Klaipeda, 4 - Warsaw
        private readonly LibraryAppDbContext _db;

        public UserSettingsService(LibraryAppDbContext db)
        {
            _db = db;
        }

        public async Task<ServiceResult<UserSettingsDto>> GetByUserIdAsync(string userId, CancellationToken cancellationToken)
        {
            var settings = await _db.UserSettings.AsNoTracking().FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);

            if (settings is null)
            {
                return ServiceResult<UserSettingsDto>.Success(new UserSettingsDto(
                    LocationId: DefaultLocationId,
                    NotifyReturnDate: false,
                    NotifyWaitlistAvailable: false,
                    NotifyWishlistAvailable: false
                    ));
            }

            return ServiceResult<UserSettingsDto>.Success(new UserSettingsDto(
                settings.LocationId,
                settings.NotifyReturnDate,
                settings.NotifyWaitlistAvailable,
                settings.NotifyWishlistAvailable
                ));
        }

        // Unlike GetByUserIdAsync, no default: a user who never saved settings has
        // no office yet. A deleted office counts as none, so they choose a new one.
        public Task<OfficeDto?> GetOfficeAsync(string userId, CancellationToken cancellationToken)
        {
            return _db.UserSettings
                .AsNoTracking()
                .Where(s => s.UserId == userId && !s.Location.IsDeleted)
                .Select(s => new OfficeDto(s.Location.Id, s.Location.Name))
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<ServiceResult<UserSettingsDto>> SaveAsync(string userId, SaveUserSettingsRequest request, CancellationToken cancellationToken)
        {
            var locationExists = await _db.Locations.AnyAsync(l => l.Id == request.LocationId!.Value, cancellationToken);

            if (!locationExists) {
                return ServiceResult<UserSettingsDto>.Failure(LocationNotFound(request.LocationId!.Value));
            }

            var settings = await _db.UserSettings.FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);

            if (settings is null)
            {
                settings = new UserSetting
                {
                    UserId = userId,
                    LocationId = request.LocationId!.Value,
                    NotifyReturnDate = request.NotifyReturnDate!.Value,
                    NotifyWaitlistAvailable = request.NotifyWaitlistAvailable!.Value,
                    NotifyWishlistAvailable = request.NotifyWishlistAvailable!.Value
                };
                _db.UserSettings.Add(settings);
            } else
            {
                settings.LocationId = request.LocationId!.Value;
                settings.NotifyReturnDate = request.NotifyReturnDate!.Value;
                settings.NotifyWaitlistAvailable = request.NotifyWaitlistAvailable!.Value;
                settings.NotifyWishlistAvailable = request.NotifyWishlistAvailable!.Value;
            }

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            } catch (DbUpdateException)
            {
                settings = await _db.UserSettings.FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);

                if (settings is null) throw;

                settings.LocationId = request.LocationId!.Value;
                settings.NotifyReturnDate = request.NotifyReturnDate!.Value;
                settings.NotifyWaitlistAvailable = request.NotifyWaitlistAvailable!.Value;
                settings.NotifyWishlistAvailable = request.NotifyWishlistAvailable!.Value;

                await _db.SaveChangesAsync(cancellationToken);
            }

            return ServiceResult<UserSettingsDto>.Success(new UserSettingsDto(
                settings.LocationId,
                settings.NotifyReturnDate,
                settings.NotifyWaitlistAvailable,
                settings.NotifyWishlistAvailable
                ));
        }

        private static ServiceError LocationNotFound(int locationId) => new(ServiceErrorType.NotFound, "Location not found", $"Location with id {locationId} does not exist.");
        
    }
}
