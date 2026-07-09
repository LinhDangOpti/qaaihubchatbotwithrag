---
name: dto-scaffold
description: 'Scaffold a new application service with DTOs and service interface following Ericsson conventions. Use when: creating a new application service, adding CRUD operations for a new entity, generating service contracts and DTOs from scratch.'
argument-hint: '<ServiceName>'
---

# DTO & Service Scaffold

Scaffolds a complete application service — interface, DTOs, and implementation — following Ericsson conventions.

## When to Use

- Adding a new application service for a new entity
- Generating CRUD contracts and DTOs from scratch
- Following the `I{Name}AppService` / `{Name}AppService` pattern

## Procedure

### Step 1 — Gather Requirements

Ask the user for:
1. **Service name** — PascalCase noun (e.g., `Customer`, `Product`, `Order`)
2. **Operations needed** — Get, GetList, Create, Update, Delete, custom
3. **Key entity properties** — names and types

### Step 2 — Create Service Interface

Path: `src/Ericsson.Application.Contracts/{ServiceName}/I{ServiceName}AppService.cs`

```csharp
Task<{Name}Dto> GetAsync(Guid id);
Task<PagedResultDto<{Name}Dto>> GetListAsync(Get{Name}ListInput input);
Task<{Name}Dto> CreateAsync(Create{Name}Input input);
Task<{Name}Dto> UpdateAsync(Guid id, Update{Name}Input input);  // id NOT in DTO
Task DeleteAsync(Guid id);
```

Rules:
- Interface named `I{ServiceName}AppService`
- All methods async, ending with `Async`
- Clear verbs: `Get`, `Create`, `Update`, `Delete`

### Step 3 — Create DTOs

Path: `src/Ericsson.Application.Contracts/{ServiceName}/Dtos/`

| File | Purpose |
|------|---------|
| `{Name}Dto.cs` | Output — minimal properties |
| `{Name}DetailedDto.cs` | Output — includes nested references |
| `Get{Name}ListInput.cs` | Pagination and filtering |
| `Create{Name}Input.cs` | Creation properties only |
| `Update{Name}Input.cs` | Update properties — **no `Id`** |

DTO rules:
- `Dto` suffix on all output types
- No logic in DTOs — properties only
- No Optimizely types (`IContent`, `ContentReference`, `*Page`, `*Block`)
- No web types (`IFormFile`, `Stream`)
- Input DTOs not shared between methods
- Include XML documentation comments

### Step 4 — Create Service Implementation

Path: `src/Ericsson.Application/{ServiceName}/{ServiceName}AppService.cs`

- Class named `{ServiceName}AppService`, implements `I{ServiceName}AppService`
- `protected virtual` helper methods (not `private`) for extensibility
- Constructor with injected dependencies
- TODO comments for business logic placeholders

### Step 5 — Provide Usage Example

Show how to inject and use the service in a controller. Remind:
- Do NOT pass `IFormFile` or Optimizely types into the service
- Controllers handle file uploads; pass `byte[]` to the service

### Step 6 — Review Checklist

- [ ] DTOs have `Dto` suffix
- [ ] DTOs in `Dtos/` subfolder
- [ ] No Optimizely types in contracts
- [ ] No web types in contracts
- [ ] Input DTOs not shared between methods
- [ ] All async methods end with `Async`
- [ ] Service follows `{Name}AppService` naming pattern

Generate all files with correct namespaces, mirroring existing services in the codebase.
