using Hangfire;
using LibraryApp.Api.Authentication;
using LibraryApp.Api.Controllers;
using LibraryApp.Api.Data;
using LibraryApp.Api.Extensions;
using LibraryApp.Api.Helpers;
using LibraryApp.Api.Options;
using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Web;
using PdfSharp.Fonts;
using Scalar.AspNetCore;

// Windows: PDFsharp keeps using the real Windows fonts, so nothing changes there.
// macOS/Linux: there is no system font support, so use the bundled font.
if (!OperatingSystem.IsWindows())
{
    GlobalFontSettings.FontResolver = new AppFontResolver();
}

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddApplicationInsightsTelemetry();

// Suggestion - add fluentvalidation later once the models are created

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<LibraryAppDbContext>(options =>
    options.UseSqlServer(connectionString,
        sql =>
        {
            sql.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null);
        }));


var origins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy.WithOrigins(origins!)
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

builder.Services.AddControllers();

builder.Services.AddApplicationServices();

// Background jobs (due-date reminders). Hangfire creates its tables in the
// "HangFire" schema of the app's database on startup.
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(connectionString));
builder.Services.AddHangfireServer();

// Validates Entra ID access tokens issued for the Library API app registration.
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

// The Hangfire dashboard is opened in a browser, which sends no bearer token. An
// admin gets this cookie from POST /api/hangfire/session (e.g. in Scalar) instead.
// Bearer stays the default scheme, and the cookie is only sent to /hangfire, so
// the API endpoints never accept it. 401/403 instead of redirects to login pages
// this API doesn't have.
builder.Services
    .AddAuthentication()
    .AddCookie(HangfireSessionController.CookieScheme, options =>
    {
        options.Cookie.Path = "/hangfire";
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        // Strict, so other sites can't make the browser trigger or delete jobs.
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        options.SlidingExpiration = false;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

// The fallback policy covers every endpoint without an [Authorize] or
// [AllowAnonymous] attribute, so a new controller is protected by default.
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    // Only users with the Entra app role "Admin" (the "roles" claim in the token).
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

    // Only admins get the dashboard cookie (POST /api/hangfire/session is AdminOnly),
    // so holding a valid one is enough.
    options.AddPolicy("HangfireDashboard", policy => policy
        .AddAuthenticationSchemes(HangfireSessionController.CookieScheme)
        .RequireAuthenticatedUser());
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi("internal", options =>
    options.AddDocumentTransformer<EntraIdSecuritySchemeTransformer>());

builder.Services.Configure<GoogleBooksOptions>(builder.Configuration.GetSection("GoogleBooks"));

builder.Services.AddHttpClient<IGoogleBooksService, GoogleBooksService>((sp, client) =>
{
    var opts = sp.GetRequiredService<IOptions<GoogleBooksOptions>>().Value;
    client.BaseAddress = new Uri(opts.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // The docs stay open so Scalar can load; the API calls it sends still need a token.
    app.MapOpenApi().AllowAnonymous();

    // Scalar signs in as the UI app registration (a public client, so PKCE and
    // no secret) and asks for a token for this API.
    var scalar = app.Configuration.GetRequiredSection("Scalar");
    app.MapScalarApiReference(options => options
            .AddDocument("internal")
            .AddPreferredSecuritySchemes(EntraIdSecuritySchemeTransformer.SchemeName)
            .AddAuthorizationCodeFlow(EntraIdSecuritySchemeTransformer.SchemeName, flow => flow
                .WithClientId(scalar["ClientId"]!)
                .WithRedirectUri(scalar["RedirectUri"]!)
                .WithSelectedScopes([scalar["Scope"]!])
                .WithPkce(Pkce.Sha256)))
        .AllowAnonymous();

    // Microsoft sends Scalar's sign-in popup back here. Scalar reads the code from the
    // popup's URL, which only works if this is a same-origin page that loads (not a 401).
    app.MapGet(new Uri(scalar["RedirectUri"]!).AbsolutePath,
            () => Results.Content("<!doctype html><title>Signing in...</title>", "text/html"))
        .AllowAnonymous()
        .ExcludeFromDescription();
}

app.UseHttpsRedirection();

// CORS runs before authentication so browser preflight requests, which never
// carry a token, are answered instead of rejected with 401.
app.UseCors("ReactApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHangfireDashboard("/hangfire", new DashboardOptions
{
    // Access is checked by the HangfireDashboard policy instead. Hangfire's own
    // default filter would only allow requests from localhost.
    Authorization = []
}).RequireAuthorization("HangfireDashboard");

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider
        .GetRequiredService<ILogger<Program>>();

    try
    {
        var dbContext = scope.ServiceProvider
                .GetRequiredService<LibraryAppDbContext>();

        await dbContext.Database.MigrateAsync();

        logger.LogInformation("Database migrations applied successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to apply migrations.");
        throw;
    }
}

// Every morning in office time. Hangfire substitutes its own token for CancellationToken.None.
app.Services.GetRequiredService<IRecurringJobManager>().AddOrUpdate<IDueReminderService>(
    "book-due-reminders",
    service => service.SendDueRemindersAsync(CancellationToken.None),
    Cron.Daily(8),
    new RecurringJobOptions { TimeZone = OfficeTime.Zone });


app.Run();
