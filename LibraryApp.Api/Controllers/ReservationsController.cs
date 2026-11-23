using System.Security.Claims;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace LibraryApp.Api.Controllers
{
    [Route("api/[controller]")]
    public class ReservationsController : ApiControllerBase
    {
        private readonly IReservationService _reservations;

        public ReservationsController(IReservationService reservations)
        {
            _reservations = reservations;
        }

        // The signed-in user's own reservations, for the My reservations page and
        // the Dashboard's My reservations card (status=borrowed).
        [HttpGet]
        [ProducesResponseType<PagedResultDto<ReservationListItemDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<PagedResultDto<ReservationListItemDto>>> GetForUser(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sort = "recent",
            [FromQuery] string? status = null,
            CancellationToken cancellationToken = default)
        {
            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _reservations.GetForUserAsync(userId, page, pageSize, sort, status, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Value)
                : ToProblem(result.Error);
        }

        // The Dashboard's tiles and due banner for the signed-in user.
        [HttpGet("summary")]
        [ProducesResponseType<ReservationSummaryDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ReservationSummaryDto>> GetSummary(CancellationToken cancellationToken)
        {
            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            return Ok(await _reservations.GetSummaryAsync(userId, cancellationToken));
        }

        // The Dashboard's reading charts for the signed-in user.
        [HttpGet("reading-stats")]
        [ProducesResponseType<ReadingStatsDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ReadingStatsDto>> GetReadingStats(CancellationToken cancellationToken)
        {
            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            return Ok(await _reservations.GetReadingStatsAsync(userId, cancellationToken));
        }

        // Called by Confirm reservation in the Check out modal.
        [HttpPost]
        [ProducesResponseType<ReservationDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ReservationDto>> Create(
            CreateReservationRequest request,
            CancellationToken cancellationToken)
        {
            // The Entra object id: stable per user, unlike the email or display name.
            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            // Saved for the due-date reminder email. The API's tokens are v1.0, which carry
            // the sign-in email as "upn" (mapped to ClaimTypes.Upn), not "preferred_username".
            var userEmail = User.FindFirst(ClaimTypes.Upn)?.Value;
            var userName = User.FindFirst("name")?.Value;

            var result = await _reservations.CreateAsync(request, userId, userEmail, userName, cancellationToken);

            return result.IsSuccess
                ? StatusCode(StatusCodes.Status201Created, result.Value)
                : ToProblem(result.Error);
        }

        // Confirm in the Check in modal on My reservations.
        [HttpPost("{id:int}/check-in")]
        [ProducesResponseType<ReservationListItemDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ReservationListItemDto>> CheckIn(
            int id,
            CheckInReservationRequest request,
            CancellationToken cancellationToken)
        {
            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            // "name" is the display name Entra ID puts in the access token.
            var authorName = User.FindFirst("name")?.Value;

            var result = await _reservations.CheckInAsync(id, request, userId, authorName, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Value)
                : ToProblem(result.Error);
        }

        // Edit on My reservations: changes the planned return date.
        [HttpPut("{id:int}")]
        [ProducesResponseType<ReservationListItemDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ReservationListItemDto>> Update(
            int id,
            UpdateReservationRequest request,
            CancellationToken cancellationToken)
        {
            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _reservations.UpdateAsync(id, request, userId, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Value)
                : ToProblem(result.Error);
        }
    }
}
