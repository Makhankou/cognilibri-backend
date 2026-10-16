# Company Library API

A RESTful ASP.NET Web API for managing a company library and book reservations.

The system allows employees to:

- Browse available books
- Reserve and borrow books
- Return borrowed books
- Rate books
- Write reviews
- Maintain a personal wishlist
- Track book availability and reservation status

The application is designed to simplify book sharing within the company and improve knowledge exchange between employees.

## Git Workflow

### Branch Strategy

The `main` branch is the production-ready branch and is protected.

### Rules

- Direct commits to `main` are not allowed.
- Direct pushes to `main` are not allowed.
- All changes must be developed in a feature branch.
- All changes must be merged through a Pull Request (PR).
- At least one code review approval is required before merging.
- All CI/CD checks must pass before a PR can be merged.

### Branch Naming Convention

All feature branches should follow this format:

```text
feature/[JIRA-ticket-number]-short-description
```
## DB Workflow

- Models live in Data/Models, when adding new models, make sure to add them to the LibraryAppDbContext class in Data/LibraryAppDbContext.cs so it registers with the database context.
- Before creating a new migration pull or merge the latest changes from the `main` branch to avoid conflicts with other migrations.
- After adding new models or properties, run the following command in the nuGet Package Manager Console (Tools -> NuGet Package Manager -> Package Manager Console) to create a migration:
```bash 
Add-Migration MigrationName -Context LibraryAppDbContext
```
- After creating the migration, apply it to the database using:
```bash
Update-Database -Context LibraryAppDbContext
```
- After running git pull, if there are new migrations, apply them to the database using the same commmand as above.


## OpenAPI / Scalar

- The scalar OpenAPI specification is available at
```bash
https://localhost:[port]/scalar
```
- Endpoints are added automatically to OpenAPI when creating a new controller

## Authentication (Azure Entra ID)

Every endpoint requires a valid Entra ID access token for the **Library API**
app registration (`Authorization: Bearer <token>`). A missing, invalid or
expired token gets `401 Unauthorized`. New controllers are protected
automatically; only mark an endpoint `[AllowAnonymous]` on purpose.

### Configuration

There are no secrets. The values are public identifiers:

| Setting | File | What it is |
|---|---|---|
| `AzureAd:TenantId` | `appsettings.json` | The company tenant |
| `AzureAd:ClientId` | `appsettings.json` | The Library API app registration. Tokens must be issued for it |
| `Scalar:ClientId` | `appsettings.Development.json` | The LibraryApp UI app registration. Scalar signs in as the UI |
| `Scalar:RedirectUri` | `appsettings.Development.json` | Where Microsoft returns after Scalar's sign-in. Must be registered on the UI app as a **Single-page application** redirect URI |
| `Scalar:Scope` | `appsettings.Development.json` | The scope exposed by the Library API (*Expose an API*) |

On Azure App Service, override any of them with App Settings using `__`
(e.g. `AzureAd__ClientId`).

### Running locally

1. One-time: `dotnet dev-certs https --trust`
2. Run with the `https` profile (the frontend and Scalar's redirect URI use port 7212):
   ```powershell
   dotnet run --project LibraryApp.Api --launch-profile https
   ```
3. You need a test account in the tenant. Ask the team lead; never commit passwords.

### Calling the API from Scalar

1. Open `https://localhost:7212/scalar`.
2. In the authentication section, choose **EntraId → Authorize** and sign in with your tenant account.
3. Send any request: Scalar adds the bearer token.

With curl, paste a token copied from Scalar or the browser's network tab:

```powershell
curl.exe -i https://localhost:7212/api/categories                                # 401
curl.exe -i -H "Authorization: Bearer <token>" https://localhost:7212/api/categories   # 200
```

### Troubleshooting

| Symptom | Likely cause |
|---|---|
| `AADSTS50011` (redirect URI mismatch) | The page's URL or port isn't registered on the UI app |
| `AADSTS65001` (consent required) | The UI app has no API permission for the Library API scope, or admin consent isn't granted |
| CORS error on `.../oauth2/v2.0/token` | The redirect URI is registered as **Web** instead of **Single-page application** |
| 401 with `error_description="The audience ... is invalid"` | The token was issued for another API (e.g. Microsoft Graph). Request the Library API scope |
| 401 with `IDW10201` in the log | The token has no `scp` claim: the scope wasn't requested |
