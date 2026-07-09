# Ericsson.Infrastructure (`src/Ericsson.Infrastructure/`)

> Data access layer — repositories, Entity Framework context, middleware, and external service integrations (cookies, Azure, third-party APIs).

## Purpose in the Architecture

Infrastructure implements the technical details of data storage and external communication. It depends on `Ericsson.Core` for domain entity models. Application depends on Infrastructure for data access. Infrastructure must not depend on Application or Website.

## Internal Structure

```
Ericsson.Infrastructure/
├── Data/
│   ├── EricssonDbContext.cs      ← EF DbContext
│   ├── Migrations/               ← EF database migrations
│   └── Mapping/                  ← Entity type configurations (Fluent API)
├── Repository/
│   └── {Entity}Repository.cs    ← Repository implementations
├── Services/
│   └── ...                      ← External service integrations (Azure, CDN, auth)
├── Middleware/
│   └── ...                      ← Custom ASP.NET Core middleware
├── Provider/
│   └── ...                      ← External data providers
├── Remote/
│   └── ...                      ← Remote API clients (HTTP-based)
├── Extensions/
│   └── ...                      ← Extension methods for infrastructure utilities
├── SqlScripts/
│   └── ...                      ← Custom stored procedures and raw SQL
└── Constants.cs
```

## Key Conventions

### Repository Pattern

- Repository class naming: `{Entity}Repository.cs`
- Location: `Repository/`
- Repositories must be async — all data access methods return `Task<T>` and end with `Async`
- Follow the `includeDetails` convention: methods that join related data take a `bool includeDetails = false` parameter:
  ```csharp
  Task<MyEntity> GetAsync(Guid id, bool includeDetails = false);
  ```
- **Never leak `IQueryable` into repository public APIs** — all querying happens inside the repository; callers receive materialized results
- Repository interfaces go in `Ericsson.Application.Contracts` (or `Ericsson.Core` for legacy) — not in Infrastructure itself

### Entity Framework

- DbContext: `EricssonDbContext.cs`
- Entity mapping: prefer `IEntityTypeConfiguration<T>` in `Data/Mapping/` over data annotations on entities
- Migrations: generated in `Data/Migrations/` — always review generated migrations before applying

### Middleware

- Middleware classes implement `IMiddleware` or follow the ASP.NET Core convention
- Registered in `Startup.cs` in the Website project
- Infrastructure middleware should not have UI concerns — it handles cross-cutting technical concerns (logging, headers, auth token processing)

## What Belongs Here

- EF DbContext and entity configurations
- Repository implementations
- External API clients (HTTP clients for third-party services)
- Database migration files
- Custom middleware
- Azure service clients
- Stored procedure SQL scripts

## What Does NOT Belong Here

- Business logic (goes in Application)
- Repository interfaces (go in Application.Contracts or Core)
- HTTP controllers (go in Website)
- Domain models (go in Core)

## Related Docs

- [modules/core.md](./core.md) — entity models used by repositories
- [add-service.md](../how-to/add-service.md) — includes infrastructure integration step
