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

            if (await NameExistsAsync(name, excludeId: null, cancellationToken))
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
                if (await NameExistsAsync(name, excludeId: null, cancellationToken))
                {
                    return DuplicateNameConflict(name);
                }

                throw;
            }

            var result = new CategoryDto(category.Id, category.Name);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType<CategoryDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CategoryDto>> Update(
            int id,
            UpdateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var category = await _db.Categories
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (category is null)
            {
                return CategoryNotFound(id);
            }

            var name = request.Name.Trim();

            if (await NameExistsAsync(name, excludeId: id, cancellationToken))
            {
                return DuplicateNameConflict(name);
            }

            category.Name = name;

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Rare case: someone else took this name at the same moment.
                if (await NameExistsAsync(name, excludeId: id, cancellationToken))
                {
                    return DuplicateNameConflict(name);
                }

                throw;
            }

            return Ok(new CategoryDto(category.Id, category.Name));
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var category = await _db.Categories
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (category is null)
            {
                return CategoryNotFound(id);
            }

            var bookCount = await CountBooksUsingCategoryAsync(id, cancellationToken);
            if (bookCount > 0)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Category is in use",
                    detail: $"{bookCount} book(s) still use this category. Reassign or remove them before deleting it.");
            }

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        private Task<bool> NameExistsAsync(string name, int? excludeId, CancellationToken cancellationToken)
        {
            var lowered = name.ToLowerInvariant();
            return _db.Categories.AnyAsync(
                c => c.Name.ToLower() == lowered && (excludeId == null || c.Id != excludeId),
                cancellationToken);
        }

        private ObjectResult DuplicateNameConflict(string name)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Category already exists",
                detail: $"A category named '{name}' already exists.");
        }

        private ObjectResult CategoryNotFound(int id)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Category not found",
                detail: $"No category with id {id} exists.");
        }

        // TODO: There is no Book entity yet, so no book can reference a category.
        // When Book is added, replace the body with a real count, for example:
        // return _db.Books.CountAsync(b => b.CategoryId == categoryId, cancellationToken);
        private Task<int> CountBooksUsingCategoryAsync(int categoryId, CancellationToken cancellationToken)
        {
            return Task.FromResult(0);
        }
    }
}
