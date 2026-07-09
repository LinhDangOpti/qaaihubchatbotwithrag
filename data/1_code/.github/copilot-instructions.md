## AI Documentation

Detailed reference docs live in `/.docs/`. Start at [`.docs/INDEX.md`](../.docs/INDEX.md) for navigation.

Quick links:

- Adding a service → `.docs/how-to/add-service.md`
- Adding a CMS plugin → `.docs/how-to/add-cms-plugin.md`
- Adding a content type → `.docs/how-to/add-content-type.md`
- AI assistant feature → `.docs/features/ai-assistant.md`
- Module docs → `.docs/modules/`

## Project Overview

Ericsson.com website built on **Optimizely CMS 12** (formerly EPiServer):
- **Backend**: C# .NET 8
- **Frontend**: React, TypeScript, SCSS (built with Vite + Webpack)
- **Database**: SQL Server
- **Hosting**: Azure

## Build & Test Commands

### Backend (C#/.NET)
```bash
# Restore dependencies
dotnet restore

# Build solution
dotnet build --configuration Release

# Run all tests
dotnet test --configuration Release --collect "Code coverage"

# Run tests for specific project
dotnet test tests/Ericsson.Core.Tests/Ericsson.Core.Tests.csproj

# Publish website
dotnet publish --configuration Release --output ./publish
```

### Frontend (TypeScript/JavaScript/SCSS)
```bash
cd src/Ericsson.Website/Static

# Install dependencies
npm ci

# Build all frontend assets (CSS + JS)
npm run build

# Run frontend unit tests (Vitest)
npm run test

# Watch mode for development
npm run watch              # Watch all (SCSS + JS)
npm run watch-sass         # Watch SCSS only
npm run watch-non-requirejs # Watch non-requirejs JS
npm run watch-requirejs    # Watch requirejs JS

# Individual build commands
npm run build-css          # Build SCSS using tsx
npm run js-build-all       # Build all JavaScript bundles
```

Frontend build process uses:
- `tsx` for TypeScript build scripts
- `vite` for modern module bundling
- `webpack` for legacy requirejs modules
- `sass` for SCSS compilation

## Architecture

### Layered Architecture Pattern

```
┌─────────────────────────────────┐
│   Ericsson.Website (Web Layer)  │  ← Controllers, Views, Components, Razor
├─────────────────────────────────┤
│   Ericsson.Application          │  ← Service implementations
│   Ericsson.Application.Contracts│  ← Service interfaces & DTOs
├─────────────────────────────────┤
│   Ericsson.Core                 │  ← Domain models, business logic
├─────────────────────────────────┤
│   Ericsson.Infrastructure       │  ← Repositories, EF Context, External APIs
└─────────────────────────────────┘
```

### Key Projects

- **Ericsson.Website**: Main Optimizely CMS web application (controllers, views, Razor components, plugins)
- **Ericsson.Application**: Service layer implementations (business workflows)
- **Ericsson.Application.Contracts**: Service interfaces, DTOs, input/output models
- **Ericsson.Core**: Domain models, core business logic, and shared services (⚠️ Core/Services will migrate to Application layer)
- **Ericsson.Infrastructure**: Data access (repositories, EF context), external service integrations, middleware
- **Ericsson.Configuration**: Application configuration management
- **Ericsson.FindSearch**: Optimizely Find search implementation
- **Ericsson.GSTSearch**: GST API search implementation
- **EPiBootstrapArea**: Bootstrap-based content area rendering for Optimizely
- **EPiServer.CdnSupport**: CDN support utilities (caching, URL rewriting)
- **Ericsson.Shared**: Shared utilities and helpers used across multiple layers

### Frontend Structure

Frontend code lives in `src/Ericsson.Website`:
- **Static/**: Main frontend assets (SCSS, TypeScript, build scripts, npm packages)
- **Components/**: Reusable UI components
- **Views/**: Razor views organized by page type
- **Plugins/**: Custom Optimizely CMS plugins with embedded frontend apps
- **modules/**: Optimizely CMS modules (admin UI extensions)

## Critical Patterns & Rules

### Application Services Layer

**Contracts** (`Ericsson.Application.Contracts`):
- One interface per service: `I{ServiceName}Service.cs` (e.g., `ICustomerService.cs`)
- DTOs in `{ServiceName}/Dtos/` folder with `Dto` suffix (e.g., `CustomerDto.cs`)
- **NEVER** expose Optimizely types (`IContent`, `*Page`, `*Block`) in contracts
- **NEVER** expose web types (`IFormFile`, `Stream`) in contracts
- **NEVER** expose entities directly—use DTOs or primitives

**Method Naming**:
- All async methods end with `Async` (e.g., `GetCustomerAsync`)
- Use clear verbs: `Get`, `Create`, `Update`, `Delete`, `Process`, `Calculate`
- Avoid ambiguous names like `Handle` or `Manage`
- Standard CRUD pattern:
  ```csharp
  Task<ProductDto> GetAsync(Guid id);
  Task<PagedResultDto<ProductDto>> GetListAsync(GetProductListInput input);
  Task<ProductDto> CreateAsync(CreateProductInput input);
  Task<ProductDto> UpdateAsync(Guid id, UpdateProductInput input);  // id NOT in DTO
  Task DeleteAsync(Guid id);
  ```

**Implementation** (`Ericsson.Application`):
- Application layer must be independent of web layer
- Implement as `{ServiceName}AppService` for `I{ServiceName}AppService`
- Prefer `protected virtual` helper methods over `private` for extensibility
- Controllers handle file uploads; pass `byte[]` to application services

**DTOs**:
- Prefer Basic DTO + Detailed DTO; avoid many variants
- Detailed DTOs include nested basic DTOs for references
- Do NOT share input DTOs between methods
- Do NOT use inheritance between input DTOs (rare exceptions only)
- Do NOT include unused properties
- Avoid logic in DTOs

### Optimizely CMS Conventions

**Content Type Properties**:
- **ALL** public properties on blocks and pages **MUST** be `virtual` for Optimizely's proxying and extensibility

**Localization**:
- Content type names: `ContentTypeNames.xml` (resource key = content type name)
- Property names: `PropertyNames.xml` (resource key = property name)
- UI strings: `Views.xml`

**Forms**:
- Form placeholder provider: `EpiFormCustomPlaceHolderProvider` handles select/multiselect label replacement
- Form submissions store selected option labels in `TempData` with `_TempData` suffix

### Frontend Conventions

**Module Loading**:
- Prefer dynamic imports over requirejs for new code
- Modal loading pattern: Use `import()` instead of requirejs-based loading

**Build System**:
- SCSS files are processed by `build-scss.ts`
- Non-requirejs JS by `build-non-requirejs.ts`
- Requirejs modules by `build-requirejs.ts`
- Modern modules by Vite

### Repository & Data Access

- No `IQueryable` leaking into public repository contracts
- Follow async + `includeDetails` conventions for repositories
- EF/SQL Server pattern: DbContext + entity mapping + repository abstraction

### Testing

- Unit tests: `tests/*Tests` projects with mocked dependencies
- Test naming: `MethodName_Scenario_ExpectedResult` or `Should_ExpectedBehavior_When_Condition`
- Include tests for permissions, validation, edge cases
- Frontend tests use Vitest

### Code Quality

- Prefer minimal, focused diffs—avoid drive-by refactors and formatting churn
- Preserve public APIs—avoid breaking changes unless explicitly requested
- Before generating new code, search for similar implementations and mirror their structure, naming, and conventions
- Follow Optimizely CMS best practices

## Local Development Setup

1. Install .NET 8 SDK
2. Install Visual Studio 2022 (v17.0+) or Rider
3. Install Node.js 22.x (check `.node-version` in `Static/` folder)
4. Clone repository and checkout `main` branch
5. Setup local database (SQL Server)
6. Configure user secrets:
   - Right-click `Ericsson.Website` → Manage User Secrets
   - Copy sections from `appsettings.Development.json` (Kestrel, ConnectionStrings, Find)
   - **CRITICAL**: Host must be exactly `https://epinet5.local` for Azure AD auth
7. Install certificate: `src/Ericsson.Website/App_Data/epinet5.local.pfx` to Trusted Root (password: `Abc123!`)
8. Add hosts entry: `127.0.0.1 epinet5.local`
9. Build frontend: `cd src/Ericsson.Website/Static && npm ci && npm run build`
10. Start site: Press F5 in Visual Studio or `dotnet run --project src/Ericsson.Website`
11. Navigate to `https://epinet5.local/episerver/cms` and sign in with Ericsson account

## Git Workflow

- **Main branch**: `main`
- **Feature branches**: `features/{YourName}/{SprintNumber}/{TicketNumber}-description`
  - Example: `features/Vuong/162/14203-location-form-submission-issue`
- Commit message format: `type: description` (e.g., `feat:`, `fix:`, `refactor:`)

## CI/CD

- Azure Pipelines: `.azure-pipelines/azure-pipelines.yml`
- Build steps:
  1. Install .NET 8 SDK and Node 22.x
  2. Run frontend tests (`npm run test`)
  3. Build frontend (`npm run build`)
  4. Restore NuGet packages
  5. Build solution
  6. Run all backend tests
  7. Publish website
  8. Create deployment package

## Layer Dependency Rules

✅ **Allowed**:
- Website → Application, Core, Infrastructure
- Application → Application.Contracts, Infrastructure
- Infrastructure → Core
- Core → (no dependencies on other layers)

❌ **Forbidden**:
- Application → Website (web types)
- Application.Contracts → Optimizely types, web types
- Core → Application, Website, Infrastructure

## Azure DevOps MCP usage

When the task involves Azure DevOps data or workflow, always check whether the Azure DevOps MCP server can help before answering.

Use Azure DevOps MCP for tasks such as:

- finding or summarizing work items,
- reading project, iteration, board, or backlog information,
- checking repository, branch, commit, or pull request context,
- inspecting pipeline or build-related information,
- linking requested code changes to Azure DevOps work tracking context.

If the needed information may exist in Azure DevOps, prefer MCP-backed answers over guessing.

## Response behavior

- Be concise, technical, and repo-aware.
- For implementation tasks, give a short plan before making non-trivial changes.
- For uncertain areas, say what needs to be inspected rather than inventing details.
- Prefer examples based on this repository’s structure and stack.
- Keep answers and code comments in English.

## Review Checklist

- [ ] Layer dependencies respected (no forbidden references)
- [ ] No `IQueryable` leaking into public repository contracts
- [ ] Repositories follow async + includeDetails conventions
- [ ] No web types (`IFormFile`, `HttpContext`) in application services
- [ ] No Optimizely types (`IContent`, `ContentReference`, `*Page`, `*Block`) in application services
- [ ] DTOs in contracts, properly validated, minimal, no logic
- [ ] All block and page public properties are `virtual`
- [ ] Service methods follow naming conventions (verbs + `Async`)
- [ ] Input DTOs not shared between methods
- [ ] EF/SQL Server integration follows DbContext + mapping + repository patterns
- [ ] Localization resources added to appropriate XML files
- [ ] Frontend changes tested in browser at `https://epinet5.local`