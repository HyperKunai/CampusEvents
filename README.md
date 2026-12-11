# Campus Events Management System (CEMS)

CampusEvents is an ASP.NET Core MVC/Razor web application built with Identity, Entity Framework Core, SQL Server / SQLite (development), project-owned CSS, and an xUnit test project (`CampusEvents.Tests`).

## Repository layout

- `CampusEvents.slnx`: Solution file
- `src/CampusEvents/`: ASP.NET Core MVC web application
- `tests/CampusEvents.Tests/`: Relational and HTTP test suite
- `docs/Project1-Traceability.md`: SRS traceability and verification record
- `docs/Production-Readiness.md`: Configuration inventory, authority matrix, data inventory, and operational control register
- `docs/Operations-SOP.md`: Planned deployment standard operating procedure (SOP)
- `docs/Recovery-and-Incident-Response.md`: Outage/restore runbook and privileged-account incident response playbook

## Prerequisites and Development configuration

- Verify the installed .NET SDK version (`dotnet --info`), target framework (`net10.0` in this repository), EF Core CLI tools (`dotnet ef --version`), and database provider setup.
- Configure `ConnectionStrings:DefaultConnection` for your isolated local development database (for example, local SQLite or local SQL Server/LocalDB).
- Configure `SeedAccounts:Organizer:Email`, `SeedAccounts:Organizer:Password`, `SeedAccounts:Administrator:Email`, and `SeedAccounts:Administrator:Password` in Development configuration / user secrets (never commit real or production credentials).

## Database and application

From the repository root:

cd src/CampusEvents
dotnet ef migrations list
dotnet ef database update
dotnet run

Stop the application with `Ctrl+C` and return to the repository root:

cd ../..

## Automated tests

From the repository root:

dotnet test ./CampusEvents.slnx

## Security, error handling, and quality checks

- Protected routes enforce server-side role, ownership, and state checks alongside anti-forgery tokens (`[ValidateAntiForgeryToken]`) on state-changing POST requests.
- Non-Development environments route unexpected exceptions to `/Home/Error` (`Views/Shared/Error.cshtml`, HTTP 500) without exposing stack traces, SQL, or connection details.
- Account POST endpoints (`/Account/Login`, `/Account/Register`) apply bounded rate limiting (`account-post`, HTTP 429 on excess), and `EventWriteLock` coordinates concurrent Event/Registration/lifecycle mutations.
- See `docs/Project1-Traceability.md` and `docs/Production-Readiness.md` for regression, browser/keyboard/viewport, single-user performance, and readiness evidence.

## Release and deployment handoff

Build and publish in `Release` configuration, record the source commit hash and artifact `SHA-256` checksum, and follow `docs/Operations-SOP.md` and `docs/Recovery-and-Incident-Response.md`. Live cloud deployment and smoke verification are completed in Lesson 10 (`AC-012` remains pending until verified on the approved deployment host).