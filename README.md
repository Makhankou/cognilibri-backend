# Company Library API

ASP.NET Core Web API for the company library. Employees browse the catalogue,
reserve and return books, rate and comment on them, and vote on a wishlist of
books to buy. Admins manage books, categories, offices and printable QR labels.

The React frontend lives in a separate repository.

## Tech stack

| Area | Technology |
|---|---|
| Runtime | .NET 10, ASP.NET Core controllers |
| Database | SQL Server, Entity Framework Core 10 (code-first migrations) |
| Authentication | Azure Entra ID bearer tokens (Microsoft.Identity.Web) |
| API docs | OpenAPI + Scalar (Development only) |
| Background jobs | Hangfire (SQL Server storage) |
| Book lookup | Google Books API |
| Email | SMTP + Handlebars templates |
| PDF / QR labels | PDFsharp 6.2.4, QRCoder |

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server. On Windows, LocalDB (installed with Visual Studio) works with the
  default connection string. On macOS/Linux, run SQL Server in Docker and
  override the connection string (see below).
- A test account in the company tenant. Ask the team lead; never commit passwords.
- Optional: [smtp4dev](https://github.com/rnwood/smtp4dev) on port 25 to catch reminder emails.

### First run

```bash
dotnet dev-certs https --trust          # one-time
dotnet user-secrets set "GoogleBooks:ApiKey" "<your key>" --project LibraryApp.Api
dotnet run --project LibraryApp.Api --launch-profile https
```

The API runs on `https://localhost:7212` (and `http://localhost:5078`).
Database migrations are applied automatically on startup, and seed data
(categories, offices, sample books and copies) is created with them.

To use another SQL Server (e.g. Docker on macOS):

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=localhost,1433;Database=LibraryAppDb;User Id=sa;Password=<pwd>;TrustServerCertificate=True" \
  --project LibraryApp.Api
```

### Calling the API

1. Open `https://localhost:7212/scalar`.
2. Choose **EntraId → Authorize** and sign in with your tenant account.
3. Send any request; Scalar adds the bearer token.

With curl, paste a token copied from Scalar or the browser's network tab:

```bash
curl -i https://localhost:7212/api/categories                                  # 401
curl -i -H "Authorization: Bearer <token>" https://localhost:7212/api/categories  # 200
```

## Configuration

Settings are read from `appsettings.json`, `appsettings.Development.json`,
user secrets and environment variables. On Azure App Service, set them as
App Settings using `__` for nesting (e.g. `Smtp__Password`).

| Setting | Where | Notes |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | appsettings.json / secrets | SQL Server database (also used by Hangfire) |
| `AzureAd:TenantId`, `AzureAd:ClientId` | appsettings.json | Public IDs of the tenant and the Library API app registration |
| `Scalar:ClientId`, `Scalar:RedirectUri`, `Scalar:Scope` | appsettings.Development.json | Scalar signs in as the UI app registration |
| `Cors:AllowedOrigins` | appsettings.Development.json / App Settings | Frontend origins allowed to call the API |
| `Frontend:BaseUrl` | appsettings.Development.json / App Settings | Used in QR-label links. Required at startup |
| `Smtp:Host`, `Port`, `FromAddress`, `EnableSsl`, `UserName` | appsettings.Development.json / App Settings | Required at startup |
| `Smtp:Password` | **secret** – App Settings only | Empty locally |
| `GoogleBooks:BaseUrl` | appsettings.json | Google Books API base URL |
| `GoogleBooks:ApiKey` | **secret** – user secrets / App Settings | Never commit it |
| `OpenLibrary:BaseUrl` | appsettings.json | Still validated at startup |

`Cors`, `Frontend`, `Smtp` and `Scalar` exist only in the Development file,
so every other environment must provide them as App Settings.

## Authentication and roles

- Every endpoint needs a valid Entra ID access token for the Library API
  (`Authorization: Bearer <token>`); otherwise it returns `401`.
- New controllers are protected automatically by a fallback policy. Mark an
  endpoint `[AllowAnonymous]` only on purpose (today only book covers, so `<img>` tags can load them).
- Admin endpoints use the `AdminOnly` policy: the token must contain the
  Entra app role `Admin`. Others get `403`.
- The user is identified by the Entra object ID (`oid`), not by email or name.

## API overview

All routes are under `/api`. Full details are in Scalar.

| Area | Endpoints |
|---|---|
| Catalogue | `GET /library?categoryId&search&page&pageSize` |
| Books | `GET /books/{id}`, `GET /books/{id}/cover` (anonymous), `GET /books/{bookId}/items/{itemId}`, `GET /items/by-code/{code}` |
| Books (admin) | `POST /books`, `GET /books/lookup?isbn=`, `GET /books/{bookId}/qr-labels?locationIds=` (PDF) |
| Comments | `GET`, `POST /books/{bookId}/comments` |
| Reservations | `GET /reservations`, `GET /reservations/summary`, `GET /reservations/reading-stats`, `POST /reservations`, `POST /reservations/{id}/check-in`, `PUT /reservations/{id}` |
| Wishlist | `GET /wishlist`, `POST /wishlist`, `POST /wishlist/{id}/vote` |
| Users | `GET /users/me`, `GET`, `POST /users/settings` |
| Categories | `GET /categories`; admin: `POST`, `PUT /{id}`, `DELETE /{id}` |
| Offices | `GET /locations`; admin: `POST`, `PUT /{id}`, `DELETE /{id}` (soft delete) |
| Hangfire (admin) | `POST /hangfire/session` |

Errors are returned as RFC 7807 `ProblemDetails` with a human-readable `detail`:
`400` validation, `404` not found, `409` conflict, `503` external service unavailable.

## Background jobs

Hangfire stores its jobs in the `HangFire` schema of the app database.

- **book-due-reminders**: runs daily at 08:00 office time. It emails users whose
  loan is due within the next two days, if they turned on
  *Notify about return date* in their settings. Each reminder is sent once;
  failed ones are retried by Hangfire.
- **Dashboard**: `/hangfire`. Browsers don't send bearer tokens, so an admin first
  calls `POST /api/hangfire/session` (e.g. from Scalar). That sets a one-hour
  cookie that only `/hangfire` accepts.

The email template is `EmailTemplates/DueReminder.hbs`.

## Project structure

```text
LibraryApp.Api/
├── Authentication/   OpenAPI security scheme for Scalar
├── Controllers/      Thin HTTP layer (ApiControllerBase maps errors to ProblemDetails)
├── Data/             DbContext, entity models, EF Core migrations
├── Dtos/             Response models
├── Requests/         Request models with validation attributes
├── Services/         Business logic, returns ServiceResult / ServiceError
├── Helpers/          ISBN, item codes, paging, office time zone
├── Options/          Typed configuration sections
├── EmailTemplates/   Handlebars email templates
└── Fonts/            Fonts for PDF labels on macOS/Linux
```

## Database workflow

- Models live in `Data/Models`. Register new ones as a `DbSet` in `Data/LibraryAppDbContext.cs`.
- Before creating a migration, merge the latest `main` to avoid conflicting migrations.
- Create a migration:

  ```bash
  # Visual Studio – Package Manager Console
  Add-Migration MigrationName -Context LibraryAppDbContext

  # CLI (needs: dotnet tool install --global dotnet-ef)
  dotnet ef migrations add MigrationName --project LibraryApp.Api
  ```

- Migrations are applied when the app starts. To apply them manually:
  `Update-Database` or `dotnet ef database update --project LibraryApp.Api`.

## Git workflow

- `main` is protected and production-ready: no direct commits or pushes.
- Work in a feature branch named `feature/[JIRA-ticket]-short-description`.
- Merge through a pull request with at least one approval and passing CI checks.

## Licences of dependencies

- **PDFsharp is pinned to 6.2.4**, the last MIT release. From 6.5.0 it is AGPL-3.0. Don't upgrade.
- **Hangfire** is LGPL-3.0. Use it only as the unmodified NuGet package.

## Troubleshooting

| Symptom | Likely cause |
|---|---|
| `AADSTS50011` (redirect URI mismatch) | The page's URL or port isn't registered on the UI app |
| `AADSTS65001` (consent required) | The UI app lacks API permission for the Library API scope, or admin consent isn't granted |
| CORS error on `.../oauth2/v2.0/token` | The redirect URI is registered as **Web** instead of **Single-page application** |
| 401, `The audience ... is invalid` | The token is for another API (e.g. Microsoft Graph). Request the Library API scope |
| 401 with `IDW10201` in the log | The token has no `scp` claim: the scope wasn't requested |
| Startup fails with an options validation error | A required `Frontend`, `Smtp` or `OpenLibrary` setting is missing |
| Book lookup fails | `GoogleBooks:ApiKey` is missing or invalid |
