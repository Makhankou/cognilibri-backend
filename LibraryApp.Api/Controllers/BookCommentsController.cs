using LibraryApp.Api.Dtos;
using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Api.Controllers
{
    // Comments on a book's detail page. Any signed-in user (fallback policy).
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
    }
}
