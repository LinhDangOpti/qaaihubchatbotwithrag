# Ericsson.Application.Contracts (`src/Ericsson.Application.Contracts/`)

> Service interfaces and DTOs — the contract layer that other projects depend on to call Application services without knowing the implementation.

## Purpose in the Architecture

This project is the boundary definition between callers (Website) and implementations (Application). It has minimal dependencies — it should not reference Optimizely, web framework types, or Infrastructure. It is the place for interfaces, DTOs, and enums that describe what services do.

## Internal Structure

```
Ericsson.Application.Contracts/
├── ContentRecommendation/Dtos/
├── DatabaseExecutor/
├── Dtos/                               ← shared/common DTOs
│   └── PagedResultDto.cs              ← pagination wrapper
├── IScheduledJobService.cs
├── SessionSpeaker/
├── User/
└── rApp/
```

## Key Conventions

- **One interface per service**: `I{Name}AppService.cs`
- **DTOs in `{ServiceName}/Dtos/` folder** — not at the root level
- **DTO suffix**: all DTO classes end with `Dto`
- **Input DTOs**: not shared between methods (`CreateXInput`, `UpdateXInput` are separate)
- **Output DTOs**: prefer Basic + Detailed pair (`XDto` + `XDetailedDto`)
- **No logic in DTOs**: only properties with public getters/setters

## What Belongs Here

- Service interfaces (`I*AppService.cs`, `I*Client.cs`)
- Data Transfer Objects (input DTOs, output DTOs, enums)
- Pagination wrappers like `PagedResultDto<T>`

## What Does NOT Belong Here

- Optimizely types: `IContent`, `ContentReference`, `PageData`, `BlockData`, `*Page`, `*Block`
- Web types: `IFormFile`, `Stream`, `HttpContext`, `IActionResult`
- Implementation classes (these go in Application)
- Business logic (not even extension methods on DTOs)
- Direct database entities

## Related Docs

- [add-service.md](../how-to/add-service.md) — full 4-file service recipe
- [modules/application.md](./application.md) — implementation side
