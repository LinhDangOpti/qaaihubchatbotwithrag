# How to Add a New CMS Admin Plugin

> CMS admin plugins extend the Optimizely editorial UI with custom tools visible to editors at `/episerver/cms`. The project has 26 plugins in `src/Ericsson.Website/Plugins/`.

## What a CMS Plugin Is

A plugin is a self-contained unit consisting of:
- A **backend controller** (C#) that handles API requests and optional Razor views
- Optionally a **frontend app** (React/TypeScript via Vite) for richer UI
- Optionally a **sidebar component** registration to appear in the CMS asset panel

The canonical example in this codebase is the **Chatbot plugin** at `src/Ericsson.Website/Plugins/Chatbot/`.

## Plugin Directory Structure

```
src/Ericsson.Website/Plugins/{PluginName}/
├── Controllers/
│   └── {PluginName}Controller.cs    ← backend controller
├── ViewModels/
│   └── {PluginName}ViewModel.cs     ← optional view models
├── Views/
│   ├── vite.config.ts               ← if React frontend
│   ├── src/
│   │   └── {PluginName}.tsx         ← React app entry
│   ├── package.json                 ← if React frontend
│   └── Index.cshtml                 ← Razor fallback view
└── {PluginName}SidebarComponent.cs  ← if sidebar widget
```

## Step-by-Step

### 1. Create the Plugin Directory

```
src/Ericsson.Website/Plugins/{PluginName}/
```

Use PascalCase for the folder name. It must match the controller class name prefix.

### 2. Create the Backend Controller

File: `src/Ericsson.Website/Plugins/{PluginName}/Controllers/{PluginName}Controller.cs`

```csharp
using EPiServer.Shell.Navigation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.{PluginName}.Controllers;

[Authorize(Roles = "WebAdmins,CmsAdmins")]
[Route("episerver/{PluginName}")]
public class {PluginName}Controller : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
```

- Always apply `[Authorize]` with appropriate roles — never leave admin plugins open
- Route under `/episerver/` to integrate with the CMS shell
- Use `Controller` base class for Razor views, or `ControllerBase` for API-only plugins

### 3. Register as a Menu Item (if needed)

To appear in the CMS top navigation, add a `MenuProvider`:

```csharp
[MenuProvider]
public class {PluginName}MenuProvider : IMenuProvider
{
    public IEnumerable<MenuItem> GetMenuItems()
    {
        yield return new UrlMenuItem("{Plugin Display Name}", 
            MenuPaths.Global + "/cms/{pluginname}",
            "/episerver/{pluginname}")
        {
            IsAvailable = context => context.CurrentUser.IsInRole("WebAdmins"),
            SortIndex = 200
        };
    }
}
```

### 4. Add a React Frontend (optional)

If the plugin needs a richer UI than Razor, add a Vite-based React app.

Create `src/Ericsson.Website/Plugins/{PluginName}/Views/vite.config.ts`:

```typescript
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import path from 'path'

export default defineConfig({
  plugins: [react()],
  build: {
    outDir: path.resolve(__dirname, '../../../../wwwroot/plugins/{pluginname}'),
    rollupOptions: {
      input: path.resolve(__dirname, 'src/{PluginName}.tsx'),
      output: {
        entryFileNames: 'main.js',
        chunkFileNames: '[name].js',
      }
    },
    emptyOutDir: true
  }
})
```

Create `src/Ericsson.Website/Plugins/{PluginName}/Views/src/{PluginName}.tsx`:

```tsx
import React from 'react'
import ReactDOM from 'react-dom/client'

function {PluginName}App() {
  return <div>{Plugin Name}</div>
}

const root = document.getElementById('root')
if (root) {
  ReactDOM.createRoot(root).render(<{PluginName}App />)
}
```

Load the built JS from your Razor view:

```html
<div id="root"></div>
<script src="/plugins/{pluginname}/main.js"></script>
```

### 5. Add a Sidebar Component (optional)

To appear as a panel in the CMS editor asset sidebar (like the AI Assistant), create:

File: `src/Ericsson.Website/Plugins/{PluginName}/{PluginName}SidebarComponent.cs`

```csharp
using EPiServer.Shell;
using EPiServer.Shell.ViewComposition;

namespace Ericsson.Website.Plugins.{PluginName};

[Component(
    PlugInAreas = PlugInArea.AssetsDefaultGroup,
    Categories = "cms",
    WidgetType = "ericssonwidgets/{pluginname}/{PluginName}Widget",
    Title = "{Plugin Display Name}",
    Description = "{Plugin description for editors}")]
public class {PluginName}SidebarComponent
{
}
```

The `WidgetType` must match what your Dojo/AMD widget module registers itself as.

### 6. Add Localization

Add to `src/Ericsson.Website/Resources/LanguageFiles/Views.xml`:

```xml
<{pluginname}>
    <title>{Plugin Display Name}</title>
</{pluginname}>
```

### 7. No module.config Required for Standard Plugins

Standard HTTP-routed plugins discovered via attribute routing do not need `module.config` registration. Only plugins that register Dojo AMD widgets or shell components need additional module registration.

## Decision: Does the Plugin Need the MCP Server?

If the plugin's AI features need to call CMS content APIs (read pages, open editors), it should communicate through the in-process MCP server rather than calling Optimizely APIs directly from frontend JavaScript. See [add-mcp-tool.md](./add-mcp-tool.md).

## Common Mistakes

| Mistake | Fix |
|---------|-----|
| Missing `[Authorize]` | Always add authorization — CMS plugins are admin tools |
| Route not under `/episerver/` | CMS shell expects this prefix |
| Calling Optimizely APIs from React frontend | Use the chatbot/MCP pattern instead |
| Vite output path mismatch | Output must land in `wwwroot/plugins/{pluginname}/` |
| Forgetting to handle React frontend in a separate `vite.config.ts` | Each plugin with a frontend has its own config |

## Reference: Chatbot Plugin Files

Study these files as your primary pattern:
- `src/Ericsson.Website/Plugins/Chatbot/AiAssistantSidebarComponent.cs` — sidebar registration
- `src/Ericsson.Website/Plugins/Chatbot/Controllers/ChatbotController.cs` — streaming controller
- `src/Ericsson.Website/Plugins/Chatbot/Views/vite.config.ts` — Vite build config
- `src/Ericsson.Website/Plugins/Chatbot/Views/src/AiChatbot.tsx` — React app entry

## Skill

Use the `/cms-plugin-scaffold` Claude skill to generate the directory structure and boilerplate files with the correct namespaces and attributes.

## Related

- [Ericsson.Website module](../modules/website.md)
- [Frontend Build](../features/frontend-build.md)
- [AI Assistant feature](../features/ai-assistant.md)
