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

            var result = await _reservations.CreateAsync(request, userId, cancellationToken);

            return result.IsSuccess
                ? StatusCode(StatusCodes.Status201Created, result.Value)
                : ToProblem(result.Error);
        }
    }
}
