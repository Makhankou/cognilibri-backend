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
    }
}
