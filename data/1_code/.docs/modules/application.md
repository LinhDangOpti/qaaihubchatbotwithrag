# Ericsson.Application (`src/Ericsson.Application/`)

> Service layer implementations — contains the business workflows that orchestrate domain models, infrastructure, and external services.

## Purpose in the Architecture

This layer sits between the Web layer and the domain/infrastructure. It depends on `Ericsson.Application.Contracts` (for interfaces and DTOs) and `Ericsson.Infrastructure` (for repositories and external services). The Web layer depends on this layer, but this layer must never depend on `Ericsson.Website`.

## Internal Structure

```
Ericsson.Application/
├── ContentRecommendation/    ← Content recommendation logic
├── DatabaseExecutor/         ← Direct database operation service
├── ScheduledJobService.cs    ← Scheduled job orchestration
├── SessionSpeaker/           ← Session speaker service
├── User/                     ← User-related services
└── rApp/                     ← rApp service
```

## Key Conventions

- Class naming: `{Name}AppService` for `I{Name}AppService`
- All async methods end with `Async`
- Use `protected virtual` helper methods, not `private`, for extensibility
- Constructor injection only — no `ServiceLocator` in Application classes
- DI registration: add to the Application layer's own DI extension (typically called from `ServiceCollectionExtensions.cs` in Website)

## What Belongs Here

- Business workflow implementations
- AI provider integrations
- Service classes that orchestrate repositories + external APIs
- MCP client implementation (`McpToolsClient.cs`) — the Application layer's only permitted way to invoke MCP tools

## What Does NOT Belong Here

- Optimizely types (`IContent`, `ContentReference`, `*Page`, `*Block`)
- Web types (`IFormFile`, `HttpContext`, `IActionResult`)
- Direct database access (use `Ericsson.Infrastructure` repositories)
- MCP tool classes (they live in `Ericsson.Website/McpServer/Tools/` because they use Optimizely types)

## Migration Notes

`Ericsson.Core/Services/` contains legacy services that predate this layer. These will migrate to `Ericsson.Application` over time. **Do not add new services to `Ericsson.Core/Services/`** — all new services go in `Ericsson.Application`.

## Related Docs

- [add-service.md](../how-to/add-service.md)
- [features/ai-assistant.md](../features/ai-assistant.md)
- [modules/application-contracts.md](./application-contracts.md)
