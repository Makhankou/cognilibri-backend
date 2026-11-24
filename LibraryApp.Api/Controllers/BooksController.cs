using LibraryApp.Api.Dtos;
using LibraryApp.Api.Requests;
using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace LibraryApp.Api.Controllers
{
    [Route("api/library")]
    public class BooksController : ApiControllerBase
    {
        private readonly IBookService _books;
        private readonly IBookLookupService _lookup;

        public BooksController(IBookService books, IBookLookupService lookup)
        {
            _books = books;
            _lookup = lookup;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<BookCatalogDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PagedResultDto<BookCatalogDto>>> GetCatalog(
            [FromQuery] int? categoryId,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 24,
            CancellationToken cancellationToken = default)
        {
            var result = await _books.GetCatalogAsync(categoryId, search, page, pageSize, cancellationToken);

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

        // One copy and whether the signed-in user can check it out (PSF2F-87).
        [HttpGet("/api/books/{bookId:int}/items/{itemId:int}")]
        [ProducesResponseType<BookItemDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookItemDto>> GetItem(
            int bookId,
            int itemId,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(CurrentUserId))
            {
                return Unauthorized();
            }

            var result = await _books.GetItemAsync(bookId, itemId, CurrentUserId, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Value)
                : ToProblem(result.Error);
        }

        // Only admins can add books to the library (PSF2F-59).
        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPost("/api/books")]
        [ProducesResponseType<BookDetailsDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<BookDetailsDto>> Create(
            CreateBookRequest request,
            CancellationToken cancellationToken)
        {
            // The Entra object id: stable per user, unlike the email or display name.
            if (string.IsNullOrEmpty(CurrentUserId))
            {
                return Unauthorized();
            }

            var result = await _books.CreateAsync(request, CurrentUserId, cancellationToken);

            return result.IsSuccess
                ? StatusCode(StatusCodes.Status201Created, result.Value)
                : ToProblem(result.Error);
        }

        // Details for an ISBN to pre-fill the register-book form, so admin-only like registering.
        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpGet("/api/books/lookup")]
        [ProducesResponseType<BookLookupDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<BookLookupDto>> Lookup(
            [FromQuery] string isbn,
            CancellationToken cancellationToken)
        {
            var result = await _lookup.LookupAsync(isbn, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Value)
                : ToProblem(result.Error);
        }

        // Anonymous because browsers load covers with <img>, which can't send a
        // bearer token. A cover is public information, like the external cover URLs.
        [AllowAnonymous]
        [HttpGet("/api/books/{id:int}/cover")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCover(int id, CancellationToken cancellationToken)
        {
            var result = await _books.GetCoverAsync(id, cancellationToken);

            if (!result.IsSuccess)
            {
                return ToProblem(result.Error);
            }

            // Value is always set on success; ServiceResult just can't tell the compiler.
            var cover = result.Value!;
            return File(cover.Content, cover.ContentType);
        }

        // Resolves a QR label's item code to its copy.
        [HttpGet("/api/items/by-code/{code}")]
        [ProducesResponseType<BookItemLocatorDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookItemLocatorDto>> FindItemByCode(string code, CancellationToken ct)
        {
            var result = await _books.FindItemByCodeAsync(code, ct);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error);
        }


        // Resolves a QR label's item code to its copy.
        [HttpGet("/api/books/by-isbn")]
        [ProducesResponseType<BookItemLocatorDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookExternalDetailsDto>> GetExternalBook(string isbn, CancellationToken ct)
        {
            var result = await _books.GetExternalBook(isbn, ct);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error);
        }
    }
}
