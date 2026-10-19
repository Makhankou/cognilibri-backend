using LibraryApp.Api.Dtos;
using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Api.Controllers
{
    [Route("api/library")]
    public class BooksController : ApiControllerBase
    {
        private readonly IBookService _books;

        public BooksController(IBookService books)
        {
            _books = books;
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
            var result = await _books.GetCatalogAsync(categoryId, page, pageSize, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Value)
                : ToSimpleProblem(result.Error);
        }

        // The catalog lives at api/library, but a single book is addressed as
        // api/books/{id} (PSF2F-58). The leading slash replaces the controller's route.
        [HttpGet("/api/books/{id:int}")]
        [ProducesResponseType<BookDetailsDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookDetailsDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _books.GetByIdAsync(id, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Value)
                : ToProblem(result.Error);
        }
    }
}
