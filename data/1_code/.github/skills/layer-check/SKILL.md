---
name: layer-check
description: 'Validate layer dependencies and architecture boundaries in the Ericsson solution. Use when: checking for forbidden references between layers, auditing application contracts for Optimizely/web types, verifying CMS content type conventions, reviewing architecture before a PR.'
---

# Layer Dependency Check

Validates that the layered architecture rules are correctly followed across the Ericsson solution.

## When to Use

- Before submitting a PR touching service contracts or application layers
- When reviewing architectural compliance
- After adding a new service or content type

## Procedure

### Step 1 — Check Application.Contracts Layer

Search `src/Ericsson.Application.Contracts/` for forbidden types:

- **Optimizely types**: `IContent`, `ContentReference`, `PageData`, `BlockData`, any `EPiServer.*` namespace
- **Web types**: `IFormFile`, `HttpContext`, `HttpRequest`, `HttpResponse`, `Stream`
- Verify all DTOs are in `Dtos/` subfolders with the `Dto` suffix

### Step 2 — Check Application Layer

- Verify `Ericsson.Application` has no `using` references to `Ericsson.Website`
- Check service implementations are named `{Name}AppService`
- Verify all async methods end with `Async`

### Step 3 — Check Repository Contracts

- Search for `IQueryable` leaking into public repository interfaces
- Verify repositories follow the async + `includeDetails` parameter pattern

### Step 4 — Check Optimizely Content Types

- Find all page and block classes in the Website project
- Verify all public properties are marked `virtual`
- Sample-check recently modified content types

### Step 5 — Check Cross-Cutting Dependencies

| Project | Must NOT reference |
|---------|-------------------|
| `Ericsson.Core` | Application, Website, Infrastructure |
| `Ericsson.Infrastructure` | Application, Website |
| `Ericsson.Application` | Website |
| `Ericsson.Application.Contracts` | Optimizely types, web types |

## Report Format

For each check, output:
- ✅ Rules followed
- ⚠️ Warning (potential issue)
- ❌ Violation (must fix)

For each violation: file path, line number, and what needs to be fixed.
