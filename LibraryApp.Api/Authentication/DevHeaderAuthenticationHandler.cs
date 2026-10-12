using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace LibraryApp.Api.Authentication
{
    // TEMPORARY development-only login until real authentication is added.
    // In Development, a request with the header "X-Test-User: <id>" is treated as
    // logged in as that user. Outside Development, nobody is logged in (every
    // protected endpoint returns 401), so this can never be used in production.
    public class DevHeaderAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "DevHeader";
        public const string HeaderName = "X-Test-User";

        private readonly IHostEnvironment _environment;

        public DevHeaderAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IHostEnvironment environment)
            : base(options, logger, encoder)
        {
            _environment = environment;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!_environment.IsDevelopment())
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var userId = Request.Headers[HeaderName].ToString().Trim();
            if (string.IsNullOrEmpty(userId))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, userId)
            };
            var identity = new ClaimsIdentity(claims, SchemeName);
            var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
