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
