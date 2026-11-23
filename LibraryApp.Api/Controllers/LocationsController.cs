using LibraryApp.Api.Dtos;
using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LibraryApp.Api.Requests;

namespace LibraryApp.Api.Controllers
{
    [Route("api/[controller]")]
    public class LocationsController : ApiControllerBase
    {
        private readonly ILocationService _locations;

        public LocationsController(ILocationService locations)
        {
            _locations = locations;
        }

        [HttpGet]
        public async Task<ActionResult<List<LocationDto>>> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _locations.GetAllAsync(cancellationToken));
        }

        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPost]
        [ProducesResponseType<LocationDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<LocationDto>> Create(
            CreateLocationRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _locations.CreateAsync(request, cancellationToken);

            return result.IsSuccess
                ? StatusCode(StatusCodes.Status201Created, result.Value)
                : ToProblem(result.Error);
        }

        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPut("{id:int}")]
        [ProducesResponseType<LocationDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<LocationDto>> Update(
            int id,
            UpdateLocationRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _locations.UpdateAsync(id, request, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Value)
                : ToProblem(result.Error);
        }

        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _locations.DeactivateAsync(id, cancellationToken);

            return result.IsSuccess
                ? NoContent()
                : ToProblem(result.Error);
        }
    }
}
