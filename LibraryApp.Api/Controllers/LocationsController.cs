using LibraryApp.Api.Data;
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
    }
}
