using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly LibraryAppDbContext _db;

        public CategoriesController(LibraryAppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetAll(CancellationToken cancellationToken)
        {
            var categories = await _db.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto(c.Id, c.Name))
                .ToListAsync(cancellationToken);

            return Ok(categories);
        }

        [HttpPost]
        [ProducesResponseType<CategoryDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CategoryDto>> Create(
            CreateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var name = request.Name.Trim();

            if (await NameExistsAsync(name, cancellationToken))
            {
                return DuplicateNameConflict(name);
            }

            var category = new Category { Name = name };
            _db.Categories.Add(category);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Rare case: someone else created the same name at the same moment,
                // and the unique index on Name blocked this insert.
                if (await NameExistsAsync(name, cancellationToken))
                {
                    return DuplicateNameConflict(name);
                }

                throw;
            }

            var result = new CategoryDto(category.Id, category.Name);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        private Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken)
        {
            var lowered = name.ToLowerInvariant();
            return _db.Categories.AnyAsync(c => c.Name.ToLower() == lowered, cancellationToken);
        }

        private ObjectResult DuplicateNameConflict(string name)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Category already exists",
                detail: $"A category named '{name}' already exists.");
        }
    }
}
