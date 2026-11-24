using System.Security.Claims;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LibraryApp.Api.Requests;

namespace LibraryApp.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class UsersController : ApiControllerBase
    {
        private readonly IUserSettingsService _userSettings;
        private readonly IAuthorizationService _authorization;

        public UsersController(IUserSettingsService userSettings, IAuthorizationService authorization)
        {
            _userSettings = userSettings;
            _authorization = authorization;
        }

        // The profile the frontend loads once after sign-in (PSF2F-51). The roles
        // are only in the API's access token, which the frontend can't read.
        [HttpGet("me")]
        [ProducesResponseType<CurrentUserDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<CurrentUserDto>> GetMe(CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(CurrentUserId))
            {
                return Unauthorized();
            }
            // The API's tokens are v1.0: the sign-in email is "upn", not "preferred_username".
            var email = User.FindFirst(ClaimTypes.Upn)?.Value;
            var name = User.FindFirst("name")?.Value;
            // Checks the same policy the admin endpoints use, so the role name lives in one place.
            var admin = await _authorization.AuthorizeAsync(User, "AdminOnly");
            var office = await _userSettings.GetOfficeAsync(CurrentUserId, cancellationToken);

            return Ok(new CurrentUserDto(CurrentUserId, name, email, office, admin.Succeeded));
        }

        [HttpGet("settings")]
        [ProducesResponseType<UserSettingsDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserSettingsDto>> GetSettings(CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(CurrentUserId))
            {
                return Unauthorized();
            }
            var result = await _userSettings.GetByUserIdAsync(CurrentUserId, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error);
        }

        [HttpPost("settings")]
        [ProducesResponseType<UserSettingsDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserSettingsDto>> SaveSettings(SaveUserSettingsRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(CurrentUserId))
            {
                return Unauthorized();
            }
            var result = await _userSettings.SaveAsync(CurrentUserId, request, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error);
        }

    }
}
