# AI Documentation Index — Ericsson CMS

> Navigation hub for all AI reference documentation. Use this to find the right doc before asking an AI tool to generate code.

## Project at a Glance

| Item | Value |
|------|-------|
| CMS | Optimizely CMS 12 |
| Backend | C# .NET 8 |
| Frontend | React, TypeScript, SCSS |
| Database | SQL Server |
| Hosting | Azure |

## Architecture Layers

```
┌────────────────────────────────────────┐
│   Ericsson.Website                     │  Controllers, Views, Plugins, McpServer
├────────────────────────────────────────┤
│   Ericsson.Application                 │  Service implementations
│   Ericsson.Application.Contracts       │  Service interfaces & DTOs
├────────────────────────────────────────┤
│   Ericsson.Core                        │  Domain models, content types, helpers
│   Ericsson.Configuration               │  Configuration classes
│   Ericsson.Abstractions                │  Interfaces & abstractions
├────────────────────────────────────────┤
│   Ericsson.Infrastructure              │  Repositories, EF, middleware, external APIs
│   Ericsson.GSTSearch                   │  GST API search (active)
│   Ericsson.FindSearch                  │  Optimizely Find (deprecated)
└────────────────────────────────────────┘
```

---

## Quick Decision Tree — "I want to add a..."

| What you're adding | Go to |
|--------------------|-------|
| New business service (e.g., newsletter, reporting) | [how-to/add-service.md](how-to/add-service.md) |
| New CMS admin plugin (UI tool for editors) | [how-to/add-cms-plugin.md](how-to/add-cms-plugin.md) |
| New content type (page or block) | [how-to/add-content-type.md](how-to/add-content-type.md) |
| New frontend module or build target | [features/frontend-build.md](features/frontend-build.md) |

---

## Document Map

### How-To Guides (highest ROI)

| Document | When to use |
|----------|-------------|
| [how-to/add-service.md](how-to/add-service.md) | Adding any new business service in the Application layer |
| [how-to/add-cms-plugin.md](how-to/add-cms-plugin.md) | Adding a new admin plugin to the CMS editorial UI |
| [how-to/add-content-type.md](how-to/add-content-type.md) | Creating a new page type or block type |

### Feature Guides (complex cross-cutting systems)

| Document | When to use |
|----------|-------------|
| [features/search.md](features/search.md) | Understanding the search providers; adding search functionality |
| [features/frontend-build.md](features/frontend-build.md) | Adding frontend assets; understanding Vite vs Webpack |

### Module Documentation (per-project reference)

| Document | Project | Key contents |
|----------|---------|-------------|
| [modules/website.md](modules/website.md) | `Ericsson.Website` | Controllers, views, plugins, McpServer |
| [modules/application.md](modules/application.md) | `Ericsson.Application` | Service implementations, DI registration |
| [modules/application-contracts.md](modules/application-contracts.md) | `Ericsson.Application.Contracts` | Interfaces, DTOs, conventions |
| [modules/core.md](modules/core.md) | `Ericsson.Core` | Domain models, content types, migration note |
| [modules/infrastructure.md](modules/infrastructure.md) | `Ericsson.Infrastructure` | Repositories, EF, middleware |
| [modules/configuration.md](modules/configuration.md) | `Ericsson.Configuration` | 24 config classes, AppSettings binding |
| [modules/gst-search.md](modules/gst-search.md) | `Ericsson.GSTSearch` | GST search provider (active) |
| [modules/find-search.md](modules/find-search.md) | `Ericsson.FindSearch` | Find search (deprecated — do not extend) |
| [modules/shared.md](modules/shared.md) | All layers | Shared conventions, helper libraries |

---

## Do Not Duplicate

These topics are owned by other documents — do not repeat them here:

- Build/test commands → [copliot-instructions.md](../.github/copilot-instructions.md)
- Git workflow and branch naming → [copliot-instructions.md](../.github/copilot-instructions.md)
- CI/CD pipeline → [copliot-instructions.md](../.github/copilot-instructions.md)
- Layer dependency rules (allowed vs forbidden) → [copliot-instructions.md](../.github/copilot-instructions.md)
- Review checklist → [copliot-instructions.md](../.github/copilot-instructions.md)
