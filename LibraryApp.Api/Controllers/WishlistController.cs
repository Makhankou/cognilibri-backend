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
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            if (!string.IsNullOrWhiteSpace(request.Isbn))
            {
                var cleanIsbn = request.Isbn.Replace("-", "").Replace(" ", "").ToLowerInvariant();

                var duplicateExists = await _db.WishlistRequests
                    .AnyAsync(r => r.RequestedByUserId == userId &&
                                   r.Status == WishlistRequestStatus.Open &&
                                   r.Isbn != null &&
                                   r.Isbn.Replace("-", "").Replace(" ", "").ToLower() == cleanIsbn,
                              cancellationToken);

                if (duplicateExists)
                {
                    return Conflict(new ProblemDetails
                    {
                        Status = StatusCodes.Status409Conflict,
                        Title = "Already in the Wishlist",
                        Detail = $"A book with ISBN '{request.Isbn}' already exists in your wishlist."
                    });
                }
            }

            var newRequest = new WishlistRequest
            {
                Title = request.Title.Trim(),
                Author = request.Author.Trim(),
                Isbn = request.Isbn?.Trim(),
                Status = WishlistRequestStatus.Open,
                RequestedAt = DateTimeOffset.UtcNow,
                RequestedByUserId = userId
            };

            _db.WishlistRequests.Add(newRequest);
            await _db.SaveChangesAsync(cancellationToken);

            var createdDto = new WishlistItemDto(
                newRequest.Id,
                newRequest.Title,
                newRequest.Author,
                newRequest.CoverUrl,
                VoteCount: 0,
                HasVoted: false,
                newRequest.RequestedAt
            );

            return CreatedAtAction(nameof(GetWishlist), new { id = newRequest.Id }, createdDto);
        }
    }
}
