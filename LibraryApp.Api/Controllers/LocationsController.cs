using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocationsController : ControllerBase
    {
        private readonly LibraryAppDbContext _db;

        public LocationsController(LibraryAppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<LocationDto>>> GetAll(CancellationToken cancellationToken)
        {
            var locations = await _db.Locations
                .AsNoTracking()
                .Where(l => !l.IsDeleted)
                .OrderBy(l => l.Name)
                .Select(l => new LocationDto(l.Id, l.Name))
                .ToListAsync(cancellationToken);

            return Ok(locations);
        }

        [HttpPost]
        [ProducesResponseType<LocationDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<LocationDto>> Create(
            CreateLocationRequest request,
            CancellationToken cancellationToken)
        {
            var name = request.Name.Trim();

            var conflict = await FindDuplicateNameConflictAsync(name, cancellationToken);
            if (conflict is not null)
            {
                return conflict;
            }

            var location = new Location { Name = name };
            _db.Locations.Add(location);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Rare case: someone else created the same name at the same moment,
                // and the unique index on Name blocked this insert.
                conflict = await FindDuplicateNameConflictAsync(name, cancellationToken);
                if (conflict is not null)
                {
                    return conflict;
                }

                throw;
            }

            var result = new LocationDto(location.Id, location.Name);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        // Checks ALL locations, including deleted ones, because the unique index
        // on Name covers deleted rows too.
        private async Task<ObjectResult?> FindDuplicateNameConflictAsync(
            string name,
            CancellationToken cancellationToken)
        {
            var lowered = name.ToLowerInvariant();

            var existing = await _db.Locations
                .AsNoTracking()
                .Where(l => l.Name.ToLower() == lowered)
                .Select(l => new { l.Name, l.IsDeleted })
                .FirstOrDefaultAsync(cancellationToken);

            if (existing is null)
            {
                return null;
            }

            var detail = existing.IsDeleted
                ? $"A location named '{existing.Name}' existed before and was deleted. Its name can't be reused."
                : $"A location named '{existing.Name}' already exists.";

            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Location already exists",
                detail: detail);
        }
    }
}
