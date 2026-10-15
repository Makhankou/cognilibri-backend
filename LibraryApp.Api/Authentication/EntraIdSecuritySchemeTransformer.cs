using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace LibraryApp.Api.Authentication
{
    // Declares the Entra ID sign-in in the OpenAPI document, so Scalar shows an
    // "Authorize" option and sends the token with every request.
    public class EntraIdSecuritySchemeTransformer : IOpenApiDocumentTransformer
    {
        public const string SchemeName = "EntraId";

        private readonly IConfiguration _configuration;

        public EntraIdSecuritySchemeTransformer(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task TransformAsync(
            OpenApiDocument document,
            OpenApiDocumentTransformerContext context,
            CancellationToken cancellationToken)
        {
            var endpoint = $"https://login.microsoftonline.com/{_configuration["AzureAd:TenantId"]}/oauth2/v2.0";
            var scope = _configuration["Scalar:Scope"]!;

            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
            document.Components.SecuritySchemes[SchemeName] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri($"{endpoint}/authorize"),
                        TokenUrl = new Uri($"{endpoint}/token"),
                        Scopes = new Dictionary<string, string> { [scope] = "Use the Library API as the signed-in user" },
                    },
                },
            };

            document.Security ??= [];
            document.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(SchemeName, document)] = [scope],
            });

            return Task.CompletedTask;
        }
    }
}
