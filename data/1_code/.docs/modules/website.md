# Ericsson.Website (`src/Ericsson.Website/`)

> The main Optimizely CMS web application — entry point for all HTTP requests, hosting controllers, Razor views, admin plugins, and the in-process MCP server.

## Purpose in the Architecture

This is the top-most layer. It depends on all other projects and orchestrates them. It handles HTTP, authentication, view rendering, and registers all services in DI. Nothing may depend on this project from below (Application, Core, Infrastructure must not reference it).

## Internal Structure

```
Ericsson.Website/
├── Controllers/           ← MVC controllers (Pages/, Blocks/, API endpoints)
├── Components/            ← Tag helper components, view components
├── Views/                 ← Razor views organized by page type
│   ├── Pages/             ← Page type views ({PageType}/Index.cshtml)
│   ├── Shared/Blocks/     ← Block type views
│   └── Shared/            ← Layouts, partials
├── Plugins/               ← 26 CMS admin plugins (each self-contained)
├── WebAPI/                ← REST API controllers (/api/...)
├── EditorDescriptors/     ← Custom property editors for CMS (AiTextBox, etc.)
├── Initialization/        ← Startup initialization modules (IInitializableModule)
├── Extensions/            ← ServiceCollectionExtensions.cs — all DI registration
├── FormsViews/            ← Custom Optimizely Forms block views
├── Reports/               ← Custom CMS report plugins
├── Resources/             ← Localization XML files (ContentTypeNames.xml, PropertyNames.xml, Views.xml)
├── Static/                ← Frontend assets (SCSS, TypeScript, Vite, Webpack)
├── Helpers/               ← View/controller helper classes
├── CdnSwitchers/          ← CDN domain mapping
└── CmsEditorPlugins/      ← Cache purge editor plugins
```

## Key Conventions

- **Controllers for page types**: `Controllers/Pages/{PageName}PageController.cs` inherits `PageController<T>`
- **Controllers for API**: `WebAPI/Controllers/` inherit `ControllerBase`, route under `/api/`
- **Plugin controllers**: `Plugins/{Name}/Controllers/{Name}Controller.cs`, route under `/episerver/`
- **All DI registration** goes in `Extensions/ServiceCollectionExtensions.cs`
- **Initialization modules** implement `IInitializableModule` and are in `Initialization/`
- **MCP tools** are static classes with `[McpServerToolType]` in `McpServer/Tools/`

## What Belongs Here

- HTTP controllers (page, block, API, plugin)
- Razor views and layouts
- CMS admin plugins
- View components and tag helpers
- MCP server tool classes (they use Optimizely types and can live here)
- DI registrations and startup configuration
- Static frontend assets

## What Does NOT Belong Here

- Business logic (goes in Application layer)
- Repository implementations (goes in Infrastructure)
- Domain models / content types (goes in Core)
- Service interfaces or DTOs (goes in Application.Contracts)
- Configuration classes (goes in Ericsson.Configuration)

## Related Docs

- [add-cms-plugin.md](../how-to/add-cms-plugin.md)
- [add-mcp-tool.md](../how-to/add-mcp-tool.md)
- [add-content-type.md](../how-to/add-content-type.md)
- [features/ai-assistant.md](../features/ai-assistant.md)
- [features/frontend-build.md](../features/frontend-build.md)
