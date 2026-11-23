using LibraryApp.Api.Dtos;
using LibraryApp.Api.Requests;
using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace LibraryApp.Api.Controllers
{
    // Comments on a book's detail page and book item pages. Any signed-in user (fallback policy).
    [Route("api/books/{bookId:int}/comments")]
    public class BookCommentsController : ApiControllerBase
    {
        private readonly IBookCommentService _comments;

        public BookCommentsController(IBookCommentService comments)
        {
            _comments = comments;
        }

        // GET /api/books/5/comments?page=1&pageSize=10&sort=newest
        [HttpGet]
        [ProducesResponseType<PagedResultDto<BookCommentDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PagedResultDto<BookCommentDto>>> Get(
            int bookId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sort = "newest",
            CancellationToken cancellationToken = default)
        {
            var result = await _comments.GetForBookAsync(bookId, page, pageSize, sort, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Value)
                : ToProblem(result.Error);
        }

        // POST /api/books/5/comments   { "text": "Great book!" }
        [HttpPost]
        [ProducesResponseType<BookCommentDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookCommentDto>> Create(
            int bookId,
            CreateBookCommentRequest request,
            CancellationToken cancellationToken)
        {
            // The Entra object id: stable per user, unlike the email or display name.
            if (string.IsNullOrEmpty(CurrentUserId))
            {
                return Unauthorized();
            }

            // "name" is the display name Entra ID puts in the access token (as at check-in).
            var authorName = User.FindFirst("name")?.Value;

            var result = await _comments.CreateAsync(bookId, request.Text, CurrentUserId, authorName, cancellationToken);

            return result.IsSuccess
                ? StatusCode(StatusCodes.Status201Created, result.Value)
                : ToProblem(result.Error);
        }
    }
}
