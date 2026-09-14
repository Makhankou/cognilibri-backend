# Git Workflow

## Branch Strategy

The `main` branch is the production-ready branch and is protected.

### Rules

- Direct commits to `main` are not allowed.
- Direct pushes to `main` are not allowed.
- All changes must be developed in a feature branch.
- All changes must be merged through a Pull Request (PR).
- At least one code review approval is required before merging.
- All CI/CD checks must pass before a PR can be merged.
- Feature branches should be created from the latest `main`.

### Branch Naming Convention

Use the following format:

``feature/[JIRA-ticket-number]-short-description

**Good examples**
feature/PSF2F-1-library-list
feature/PSF2F-2-add-library-item
