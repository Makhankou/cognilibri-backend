using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Requests;
using LibraryApp.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Api.Services
{
    public class LocationService : ILocationService
    {
        private readonly LibraryAppDbContext _db;

        public LocationService(LibraryAppDbContext db)
        {
            _db = db;
        }

        public Task<List<LocationDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            return _db.Locations
                .AsNoTracking()
                .Where(l => !l.IsDeleted)
                .OrderBy(l => l.Name)
                .Select(l => new LocationDto(l.Id, l.Name, l.Address, _db.BookItems.Count(i => i.LocationId == l.Id)))
                .ToListAsync(cancellationToken);
        }

        public async Task<ServiceResult<LocationDto>> CreateAsync(
            CreateLocationRequest request,
            CancellationToken cancellationToken)
        {
            var name = request.Name.Trim();

            var conflict = await FindDuplicateNameAsync(name, excludeId: null, cancellationToken);
            if (conflict is not null)
            {
                return ServiceResult<LocationDto>.Failure(conflict);
            }

            var location = new Location { Name = name, Address = TrimToNull(request.Address) };
            _db.Locations.Add(location);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Rare case: someone else created the same name at the same moment,
                // and the unique index on Name blocked this insert.
                conflict = await FindDuplicateNameAsync(name, excludeId: null, cancellationToken);
                if (conflict is not null)
                {
                    return ServiceResult<LocationDto>.Failure(conflict);
                }

                throw;
            }

            // A new office has no copies yet.
            return ServiceResult<LocationDto>.Success(new LocationDto(location.Id, location.Name, location.Address, 0));
        }

        public async Task<ServiceResult<LocationDto>> UpdateAsync(
            int id,
            UpdateLocationRequest request,
            CancellationToken cancellationToken)
        {
            // Deleted offices are hidden everywhere else, so they're "not found" here too.
            var location = await _db.Locations
                .FirstOrDefaultAsync(l => l.Id == id && !l.IsDeleted, cancellationToken);

            if (location is null)
            {
                return ServiceResult<LocationDto>.Failure(NotFound(id));
            }

            var name = request.Name.Trim();

            var conflict = await FindDuplicateNameAsync(name, excludeId: id, cancellationToken);
            if (conflict is not null)
            {
                return ServiceResult<LocationDto>.Failure(conflict);
            }

            location.Name = name;
            location.Address = TrimToNull(request.Address);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Rare case: someone else took this name at the same moment.
                conflict = await FindDuplicateNameAsync(name, excludeId: id, cancellationToken);
                if (conflict is not null)
                {
                    return ServiceResult<LocationDto>.Failure(conflict);
                }

                throw;
            }

            var copiesCount = await _db.BookItems.CountAsync(i => i.LocationId == id, cancellationToken);

            return ServiceResult<LocationDto>.Success(
                new LocationDto(location.Id, location.Name, location.Address, copiesCount));
        }

        public async Task<ServiceResult> DeactivateAsync(int id, CancellationToken cancellationToken)
        {
            // Already-deactivated offices are treated as not found, consistent with GET and PUT.
            var location = await _db.Locations
                .FirstOrDefaultAsync(l => l.Id == id && !l.IsDeleted, cancellationToken);

            if (location is null)
            {
                return ServiceResult.Failure(NotFound(id));
            }

            // Soft delete: keep the row so book history stays linked to this office.
            location.IsDeleted = true;
            await _db.SaveChangesAsync(cancellationToken);

            return ServiceResult.Success();
        }

        // Checks ALL locations, including deleted ones, because the unique index
        // on Name covers deleted rows too. Pass excludeId when renaming, so the
        // location being renamed doesn't count as its own duplicate.
        // Returns null when the name is free.
        private async Task<ServiceError?> FindDuplicateNameAsync(
            string name,
            int? excludeId,
            CancellationToken cancellationToken)
        {
            var lowered = name.ToLowerInvariant();

            var existing = await _db.Locations
                .AsNoTracking()
                .Where(l => l.Name.ToLower() == lowered && (excludeId == null || l.Id != excludeId))
                .Select(l => new { l.Name, l.IsDeleted })
                .FirstOrDefaultAsync(cancellationToken);

            if (existing is null)
            {
                return null;
            }

            var detail = existing.IsDeleted
                ? $"A location named '{existing.Name}' existed before and was deleted. Its name can't be reused."
                : $"A location named '{existing.Name}' already exists.";

            return new ServiceError(ServiceErrorType.Conflict, "Location already exists", detail);
        }

        private static string? TrimToNull(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static ServiceError NotFound(int id) => new(
            ServiceErrorType.NotFound,
            "Location not found",
            $"No location with id {id} exists.");
    }
}
