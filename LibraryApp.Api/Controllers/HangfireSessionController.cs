using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace LibraryApp.Api.Controllers
{
    // Lets an admin open the Hangfire dashboard (/hangfire), which a browser opens
    // without a bearer token. Call this with a token (e.g. from Scalar on this API's
    // site): the browser keeps the cookie and sends it to /hangfire for an hour.
    // No service: it only turns the token's Admin role into a cookie.
    [Route("api/hangfire/session")]
    public class HangfireSessionController : ApiControllerBase
    {
        public const string CookieScheme = "HangfireDashboard";

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Create()
        {
            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId)], CookieScheme);
            await HttpContext.SignInAsync(CookieScheme, new ClaimsPrincipal(identity));

            return NoContent();
        }
    }
}
