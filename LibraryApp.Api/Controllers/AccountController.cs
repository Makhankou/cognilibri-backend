using System.Security.Claims;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace LibraryApp.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class AccountController : ApiControllerBase
    {
        private readonly IUserSettingsService _userSettings;

        public AccountController(IUserSettingsService userSettings)
        {
            _userSettings = userSettings;
        }

        [HttpGet("settings")]
        [ProducesResponseType<UserSettingsDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserSettingsDto>> GetSettings(CancellationToken cancellationToken)
        {
            var userId = User.GetObjectId()!;
            var result = await _userSettings.GetByUserIdAsync(userId, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error);
        }

        [HttpPost("settings")]
        [ProducesResponseType<UserSettingsDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserSettingsDto>> SaveSettings(SaveUserSettingsRequest request, CancellationToken cancellationToken)
        {
            var userId = User.GetObjectId()!;
            var result = await _userSettings.SaveAsync(userId, request, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error);
        }

    }
}
