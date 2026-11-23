using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace LibraryApp.Api.Controllers
{
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        // Turns a service error into a ProblemDetails response created by Problem(),
        // which adds standard fields such as "type". Used by Categories and Locations.
        protected ObjectResult ToProblem(ServiceError error)
        {
            return Problem(statusCode: ToStatusCode(error.Type), title: error.Title, detail: error.Detail);
        }

        // Builds the ProblemDetails object directly, with only status, title and detail,
        // the way the Books and Wishlist endpoints did before the refactoring.
        // Keeps their error responses unchanged.
        protected ObjectResult ToSimpleProblem(ServiceError error)
        {
            var statusCode = ToStatusCode(error.Type);

            return StatusCode(statusCode, new ProblemDetails
            {
                Status = statusCode,
                Title = error.Title,
                Detail = error.Detail
            });
        }

        protected string? CurrentUserId => User != null ? User.GetObjectId() : null;

        private static int ToStatusCode(ServiceErrorType type)
        {
            return type switch
            {
                ServiceErrorType.Validation => StatusCodes.Status400BadRequest,
                ServiceErrorType.NotFound => StatusCodes.Status404NotFound,
                ServiceErrorType.Conflict => StatusCodes.Status409Conflict,
                ServiceErrorType.Unavailable => StatusCodes.Status503ServiceUnavailable,
                _ => StatusCodes.Status500InternalServerError
            };
        }
    }
}
