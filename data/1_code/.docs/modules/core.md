# Ericsson.Core (`src/Ericsson.Core/`)

> Domain models, CMS content types, core business logic, and shared helpers. This is the heart of the domain — it has no dependencies on other Ericsson projects.

## Purpose in the Architecture

Core is the innermost layer. It depends on nothing in the project (only external packages like EPiServer SDK). Infrastructure, Application, and Website all depend on Core for domain models and content types. Core must never depend on Application, Website, or Infrastructure.

## Internal Structure

```
Ericsson.Core/
├── Models/
│   ├── Pages/             ← Page types (inherit PageData)
│   ├── Blocks/            ← Block types (inherit BlockData)
│   └── Entities/          ← EF entity models
├── Business/
│   ├── EditorDescriptors/ ← Custom CMS property editors
│   └── ...                ← Business logic helpers
├── Services/              ← ⚠️ Legacy services (migrating to Application)
│   └── Interfaces/        ← Legacy interfaces
├── Helpers/               ← Utility helpers (McpServerHelper, etc.)
├── Factories/             ← Object factories
├── MappingProfiles/       ← AutoMapper profiles
├── PropertyDefinitions/   ← Custom CMS property types
├── Schedulers/            ← Scheduled job base classes
├── ContentProviders/      ← Custom content providers
├── Injection/             ← Core-level DI setup
├── Exceptions/            ← Custom exception types
└── Global.cs              ← Global constants
```

## Key Conventions

- **All public properties on page/block classes MUST be `virtual`** — required for Optimizely's Castle DynamicProxy
- Content type GUIDs must be unique project-wide
- Content type localization: class name in `ContentTypeNames.xml`, property names in `PropertyNames.xml`
- Helpers are stateless utility classes; they may use Optimizely APIs
- `McpServerHelper` is used by MCP tool classes in Website — it lives here because tools are static but helpers can be instance classes

## Migration Notes: Core/Services

`Core/Services/` contains legacy services that were written before the Application layer existed. These are actively being migrated to `Ericsson.Application`. 

**Do not add new services here.** All new services go in `Ericsson.Application` with interfaces in `Ericsson.Application.Contracts`.

When you encounter a service in `Core/Services/` that you need to extend, consider whether it should be migrated as part of your work.

## What Belongs Here

- CMS page and block types
- EF entity models (database tables)
- Domain constants and enums (`Global.cs`)
- Stateless utility helpers
- AutoMapper profiles
- Custom CMS property definitions
- Exception types

## What Does NOT Belong Here

- Application business workflows (goes in Application)
- Repository implementations (goes in Infrastructure)
- HTTP/web concerns (goes in Website)
- DTOs (goes in Application.Contracts)
- New services (goes in Application)

## Related Docs

- [add-content-type.md](../how-to/add-content-type.md) — creating page/block types
- [modules/infrastructure.md](./infrastructure.md) — entity repositories
