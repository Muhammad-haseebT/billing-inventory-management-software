# Architecture

## Stack
- Language: C# / .NET 8.
- Desktop: WinForms (existing) or WPF.
- Web: ASP.NET Core + Blazor Server or Web API + React.
- Database: SQLite (local/offline), SQL Server (shared/web).
- ORM: Entity Framework Core 8.

## Layers
- Data: DbContext, entities, migrations.
- Services: business logic, validation.
- UI: desktop forms / web components.

## Key Patterns
- Offline-first desktop with local SQLite.
- Web uses shared database with auth by license key (no user accounts in v1).
- One-time license stored locally and validated.

## Security
- Input validation in services.
- No hardcoded secrets.
- License key check at startup.

## Packaging
- Desktop: single-file installer.
- Web: Docker container or IIS.