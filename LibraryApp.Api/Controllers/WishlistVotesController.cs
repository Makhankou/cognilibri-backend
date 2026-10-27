using LibraryApp.Api.Dtos;
using LibraryApp.Api.Services;
using LibraryApp.Api.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace LibraryApp.Api.Controllers
{
    [Route("api/[controller]")]
    public class WishlistVotesController : ApiControllerBase
    {
        private readonly IWishlistVoteService _wishlistVoteService;

        public WishlistVotesController(IWishlistVoteService wishlistVoteService)
        {
            _wishlistVoteService = wishlistVoteService;
        }

        [HttpPost("{id:guid}/vote")]
        [Authorize]
        [ProducesResponseType(typeof(WishlistVoteResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> ToggleVote([FromRoute] int id, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            try
            {
                var response = await _wishlistVoteService.ToggleVoteAsync(id, userId, cancellationToken);
                return Ok(response);
            } catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
