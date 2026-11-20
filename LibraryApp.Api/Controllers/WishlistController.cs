using LibraryApp.Api.Dtos;
using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace LibraryApp.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class WishlistController : ApiControllerBase
    {
        private readonly IWishlistService _wishlist;

        public WishlistController(IWishlistService wishlist)
        {
            _wishlist = wishlist;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<WishlistItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<PagedResultDto<WishlistItemDto>>> GetWishlist(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 23,
            [FromQuery] string sort = "recommended",
            CancellationToken cancellationToken = default)
        {
            // The Entra object id: stable per user, unlike the email or display name.
            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _wishlist.GetWishlistAsync(userId, page, pageSize, sort, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Value)
                : ToSimpleProblem(result.Error);
        }

        [HttpPost]
        [ProducesResponseType(typeof(WishlistItemDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create(
            [FromBody] CreateWishlistRequest request,
            CancellationToken cancellationToken)
        {
            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _wishlist.CreateWishlistRequestAsync(request, userId, cancellationToken);

            if (!result.IsSuccess)
            {
                return ToProblem(result.Error);
            }

            return CreatedAtAction(nameof(GetWishlist), new { id = result.Value!.Id }, result.Value);
        }

        [HttpPost("{id:int}/vote")]
        [Authorize]
        [ProducesResponseType(typeof(WishlistVoteResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> ToggleVote([FromRoute] int id, CancellationToken cancellationToken)
        {
            var userId = User.GetObjectId();

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            try
            {
                var response = await _wishlist.ToggleVoteAsync(id, userId, cancellationToken);
                return Ok(response);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
