using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Api.Controllers
{
    [ApiController]
    [Route("api/controller")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryAppDbContext _db;

        public BooksController(LibraryAppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<BookCatalogDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PagedResultDto<BookCatalogDto>>> GetCatalog(
            [FromQuery] int? categoryId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 24,
            CancellationToken cancellationToken = default)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid pagination parameters",
                    Detail = "Page must be at least 1 and pageSize must be between 1 and 100."
                });
            }

            if (categoryId.HasValue && categoryId.Value <= 0)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid categoryId",
                    Detail = "categoryId must be a positive integer."
                });
            }

            if (categoryId.HasValue)
            {
                var categoryExists = await _db.Categories
                    .AnyAsync(c => c.Id == categoryId.Value, cancellationToken);

                if (!categoryExists)
                {
                    return NotFound(new ProblemDetails
                    {
                        Status = StatusCodes.Status404NotFound,
                        Title = "Category not found",
                        Detail = "Category not found."
                    });
                }
            }

            var offset = ((long)page - 1) * pageSize;

            if (offset > int.MaxValue)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid pagination parameters",
                    Detail = "The requested page is too large."
                });
            }

            if (offset > int.MaxValue)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid pagination parameters",
                    Detail = "The requested page is too large."
                });
            }

            var query = _db.Books
                .AsNoTracking()
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(b => b.Categories.Any(c => c.Id == categoryId.Value));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var items = await query
                .OrderBy(b => b.Title.ToLower())
                .ThenBy(b => b.Id)
                .Skip((int)offset)
                .Take(pageSize)
                .Select(b => new BookCatalogDto(
                    b.Id,
                    b.Title,
                    b.Author,
                    b.CoverUrl,
                    b.RatingCount > 0 ? b.Rating : null,
                    b.RatingCount,
                    b.Copies > 0 ? "Available" : "Unavailable",
                    b.Categories
                        .Select(c => c.Id)
                        .OrderBy(id => id)
                        .ToList()
                ))
                .ToListAsync(cancellationToken);

            return Ok(new PagedResultDto<BookCatalogDto>(
                items,
                totalCount,
                page,
                pageSize,
                totalPages
            ));
        }
    }
}
