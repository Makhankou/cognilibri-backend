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