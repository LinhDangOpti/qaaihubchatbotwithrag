# How to Add a New Application Service

> Use this when you need to add a new business capability that isn't already handled by an existing service.

## When to Add a Service vs Extend an Existing One

Add a new service when the domain concept is distinct (e.g., "Newsletter" is different from "User"). Extend an existing service when the new operation belongs to the same entity or concept (e.g., adding `ArchiveAsync` to an existing `IArticleAppService`).

Rule: one interface per bounded domain concept.

## The Four Required Files

Every new service needs exactly these four files:

```
src/Ericsson.Application.Contracts/{Name}/
    I{Name}AppService.cs          ← interface
    Dtos/
        {Name}Dto.cs              ← basic output DTO
        {Name}DetailedDto.cs      ← detailed output DTO (optional)
        Get{Name}ListInput.cs     ← list query input
        Create{Name}Input.cs      ← create input
        Update{Name}Input.cs      ← update input (no Id property)

src/Ericsson.Application/{Name}/
    {Name}AppService.cs           ← implementation
```

DI registration goes in `src/Ericsson.Application/Extensions/ServiceCollectionExtensions.cs` or a similar DI extension in that project.

## Step-by-Step

### 1. Create the Interface

File: `src/Ericsson.Application.Contracts/{Name}/I{Name}AppService.cs`

```csharp
namespace Ericsson.Application.Contracts.{Name};

public interface I{Name}AppService
{
    Task<{Name}Dto> GetAsync(Guid id);
    Task<PagedResultDto<{Name}Dto>> GetListAsync(Get{Name}ListInput input);
    Task<{Name}Dto> CreateAsync(Create{Name}Input input);
    Task<{Name}Dto> UpdateAsync(Guid id, Update{Name}Input input);  // id NOT in DTO
    Task DeleteAsync(Guid id);
}
```

All methods must end with `Async`. Use clear verbs: `Get`, `Create`, `Update`, `Delete`, `Process`, `Calculate`. Avoid `Handle` or `Manage`.

### 2. Create the DTOs

All DTOs go in `src/Ericsson.Application.Contracts/{Name}/Dtos/`.

**Output DTOs** (never expose Optimizely types, `IContent`, `*Page`, `*Block`, `HttpContext`, or `IFormFile`):

```csharp
// {Name}Dto.cs — minimal, used in lists
public class {Name}Dto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
}

// {Name}DetailedDto.cs — full detail, includes nested basic DTOs for references
public class {Name}DetailedDto : {Name}Dto
{
    public string Description { get; set; }
    public AuthorDto Author { get; set; }
}
```

**Input DTOs** (do NOT share between methods):

```csharp
// Get{Name}ListInput.cs
public class Get{Name}ListInput
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SearchTerm { get; set; }
}

// Create{Name}Input.cs
public class Create{Name}Input
{
    public string Title { get; set; }
    // only creation-relevant properties
}

// Update{Name}Input.cs — NO Id property (id passed as route parameter)
public class Update{Name}Input
{
    public string Title { get; set; }
    // only update-relevant properties
}
```

Rules:
- Suffix all DTOs with `Dto`
- No logic in DTOs, only properties with public getters/setters
- No inheritance between input DTOs (except rare abstract base cases)
- Do not include unused properties

### 3. Create the Implementation

File: `src/Ericsson.Application/{Name}/{Name}AppService.cs`

```csharp
namespace Ericsson.Application.{Name};

public class {Name}AppService : I{Name}AppService
{
    private readonly IRepository _repository;

    public {Name}AppService(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<{Name}Dto> GetAsync(Guid id)
    {
        // implementation
    }

    // Use protected virtual helpers for shared logic
    protected virtual {Name}Dto MapToDto({Entity} entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title
    };
}
```

Use `protected virtual` helper methods, not `private`, so subclasses can override them.

### 4. Register in DI

Add to the application layer's DI extension:

```csharp
services.AddScoped<I{Name}AppService, {Name}AppService>();
```

### 5. Add Configuration (if needed)

If the service needs settings, add a configuration class in `src/Ericsson.Configuration/` following the pattern of `AiAssistantConfiguration.cs`:

```csharp
public class {Name}Configuration
{
    private const string SectionName = "{Name}";

    public {Name}Configuration(IConfiguration configuration)
    {
        configuration.GetSection(SectionName).Bind(this);
    }

    public string ApiKey { get; set; }
}
```

Register as singleton: `services.AddSingleton<{Name}Configuration>();`

### 6. Add Infrastructure (if data access is needed)

If the service needs database access, create a repository interface in `Ericsson.Application.Contracts` (or reuse from `Ericsson.Core`) and implement in `src/Ericsson.Infrastructure/Repository/`.

## Use in a Controller

```csharp
public class {Name}Controller : Controller
{
    private readonly I{Name}AppService _service;

    public {Name}Controller(I{Name}AppService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Create{Name}Input input)
    {
        var result = await _service.CreateAsync(input);
        return Ok(result);
    }
}
```

Controllers handle file uploads — pass `byte[]`, not `IFormFile`, into the service.

## Quick Reference: What NOT to Do

| Wrong | Correct |
|-------|---------|
| Return `IContent` or `PageData` from service | Return a DTO |
| Accept `IFormFile` in service | Accept `byte[]` |
| Put business logic in DTOs | Business logic in service |
| Share `CreateInput` for update | Separate `UpdateInput` |
| Put service in `Ericsson.Core/Services/` | Put in `Ericsson.Application/` |
| Methods without `Async` suffix | All async methods end with `Async` |

## Skill

Use the `/dto-scaffold` skill to generate the boilerplate once you know the entity name and operations needed. This how-to explains the reasoning; the skill does the file generation.

## Related

- [Application Contracts module](./../modules/application-contracts.md)
- [Application module](./../modules/application.md)
- [Layer dependency rules](../../CLAUDE.md)
