using LibraryApp.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Api.Controllers
{
    // Tells the frontend what the signed-in user may do, so it can hide admin
    // actions (PSF2F-86). The roles are only in the API's access token, which
    // the frontend can't read. No service: it reads the token, not the database.
    [Route("api/me")]
    public class MeController : ApiControllerBase
    {
        private readonly IAuthorizationService _authorization;

        public MeController(IAuthorizationService authorization)
        {
            _authorization = authorization;
        }

        [HttpGet]
        [ProducesResponseType<CurrentUserDto>(StatusCodes.Status200OK)]
        public async Task<ActionResult<CurrentUserDto>> Get()
        {
            // Checks the same policy the admin endpoints use, so the role name lives in one place.
            var admin = await _authorization.AuthorizeAsync(User, "AdminOnly");

            return Ok(new CurrentUserDto(admin.Succeeded));
        }
    }
}
