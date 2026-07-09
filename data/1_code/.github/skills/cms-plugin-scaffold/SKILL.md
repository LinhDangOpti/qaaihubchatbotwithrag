---
name: cms-plugin-scaffold
description: 'Scaffold a new CMS admin plugin with controller, optional React frontend, and sidebar registration following Ericsson conventions. Use when: creating a new Optimizely CMS admin plugin, adding a sidebar panel to the CMS editor, scaffolding a plugin with a React UI.'
argument-hint: '<PluginName>'
---

# CMS Plugin Scaffold

Scaffolds a new Optimizely CMS admin plugin — backend controller, optional React/TypeScript frontend, and optional sidebar panel registration.

## When to Use

- Creating a new CMS admin plugin under `/episerver/`
- Adding a sidebar panel to the CMS editor (like the AI Assistant)
- Setting up a plugin with a Vite/React frontend

## Reference Files

Study these before generating:
- `src/Ericsson.Website/Plugins/Chatbot/` — canonical plugin example
- `src/Ericsson.Website/Plugins/Chatbot/AiAssistantSidebarComponent.cs` — sidebar pattern
- `.ai/how-to/add-cms-plugin.md` — full decision guide

## Procedure

### Step 1 — Gather Requirements

Ask for:
1. **Plugin name** — PascalCase (e.g., `MediaCleaner`, `ReportExporter`)
2. **What it does** — 1-2 sentences
3. **Frontend** — React/TypeScript, or Razor-only?
4. **Sidebar panel** — Should it appear as a CMS sidebar panel?
5. **Authorization roles** — default: `"WebAdmins,CmsAdmins"`

### Step 2 — Create Directory Structure

```
src/Ericsson.Website/Plugins/{PluginName}/
├── Controllers/
│   └── {PluginName}Controller.cs
├── ViewModels/                      (if needed)
│   └── {PluginName}ViewModel.cs
└── Views/
    └── Index.cshtml
```

If React frontend, add inside `Views/`:
```
├── vite.config.ts
├── package.json
├── tsconfig.json
└── src/
    └── {PluginName}.tsx
```

### Step 3 — Generate Backend Controller

Path: `src/Ericsson.Website/Plugins/{PluginName}/Controllers/{PluginName}Controller.cs`

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.{PluginName}.Controllers;

[Authorize(Roles = "{roles}")]
[Route("episerver/{pluginname-lowercase}")]
public class {PluginName}Controller : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
```

Rules:
- Always include `[Authorize]` with the specified roles
- Route must be under `/episerver/`
- Use `Controller` (not `ControllerBase`) for Razor views

### Step 4 — Generate React Frontend (if requested)

`vite.config.ts` — mirror `Plugins/Chatbot/Views/vite.config.ts`:
- Output to: `../../../../wwwroot/plugins/{pluginname}/`
- Entry: `src/{PluginName}.tsx`
- Single output file: `main.js`

`{PluginName}.tsx`:
```tsx
import React from 'react'
import ReactDOM from 'react-dom/client'

function {PluginName}App() {
  return <div className="{plugin-name}-app">{Plugin Display Name}</div>
}

const root = document.getElementById('root')
if (root) {
  ReactDOM.createRoot(root).render(<{PluginName}App />)
}
```

`Views/Index.cshtml` — load the built JS:
```html
<div id="root"></div>
<script src="/plugins/{pluginname}/main.js"></script>
```

### Step 5 — Generate Sidebar Component (if requested)

Path: `src/Ericsson.Website/Plugins/{PluginName}/{PluginName}SidebarComponent.cs`

```csharp
using EPiServer.Shell;
using EPiServer.Shell.ViewComposition;

namespace Ericsson.Website.Plugins.{PluginName};

[Component(
    PlugInAreas = PlugInArea.AssetsDefaultGroup,
    Categories = "cms",
    WidgetType = "ericssonwidgets/{pluginname}/{PluginName}Widget",
    Title = "{Plugin Display Name}",
    Description = "{Plugin description}")]
public class {PluginName}SidebarComponent
{
}
```

### Step 6 — Add Localization Entry

Add to `src/Ericsson.Website/Resources/LanguageFiles/Views.xml`:
```xml
<{pluginname}>
    <title>{Plugin Display Name}</title>
</{pluginname}>
```

### Step 7 — Output Summary Checklist

- [ ] `Controllers/{PluginName}Controller.cs` — `[Authorize]` and correct route
- [ ] `Views/Index.cshtml` created
- [ ] React frontend scaffolded (if requested): `vite.config.ts`, `src/{PluginName}.tsx`
- [ ] `{PluginName}SidebarComponent.cs` created (if requested)
- [ ] Localization entry added to `Views.xml`
- [ ] If React: run `npm install` in `Views/`, then `npx vite build`
