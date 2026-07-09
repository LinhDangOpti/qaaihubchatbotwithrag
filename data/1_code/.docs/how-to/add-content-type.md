# How to Add a New Content Type (Page or Block)

> Content types are the CMS's building blocks. Pages are standalone content with URLs; blocks are reusable content fragments embedded in pages via content areas.

## The `virtual` Property Rule — Why It Exists

Optimizely uses Castle DynamicProxy to create runtime subclasses of your content type classes. This enables lazy loading of properties, change tracking, permission checking, and content area rendering. **Any property that is not `virtual` silently breaks Optimizely's proxy** — the property appears fine locally but fails in ways that are hard to debug (properties not persisting, change tracking not working, content area items disappearing).

**Always make every public property `virtual`. No exceptions.**

## Page Type vs Block Type

| | Page type | Block type |
|--|-----------|------------|
| Base class | `PageData` | `BlockData` |
| Has URL | Yes | No |
| Lives in | `Ericsson.Core/Models/Pages/` | `Ericsson.Core/Models/Blocks/` |
| Needs controller | Yes (`{TypeName}Controller.cs`) | No (rendered in content area) |
| Needs Razor view | Yes (`Views/Pages/{TypeName}/`) | Yes (`Views/Shared/Blocks/`) |

## Step-by-Step: Adding a Block Type

### 1. Create the Block Class

File: `src/Ericsson.Core/Models/Blocks/{BlockName}Block.cs`

```csharp
using EPiServer.Core;
using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Blocks;

[ContentType(
    GUID = "{generate-a-fresh-guid-here}",
    GroupName = "{CategoryName}")]
public class {BlockName}Block : BlockData
{
    [Display(Name = "Heading", Order = 10, GroupName = SystemTabNames.Content)]
    public virtual string Heading { get; set; }

    [Display(Name = "Body Text", Order = 20, GroupName = SystemTabNames.Content)]
    public virtual XhtmlString Body { get; set; }

    [Display(Name = "Image", Order = 30, GroupName = SystemTabNames.Content)]
    [AllowedTypes(typeof(ImageData))]
    public virtual ContentReference Image { get; set; }
}
```

**GUID**: Must be unique project-wide. Generate a fresh one — never copy an existing GUID. Use Visual Studio "Create GUID" tool or any online GUID generator.

**GroupName**: Controls which tab in the content type picker this appears under. Common values: `"Content"`, `"Media"`, `"Navigation"`. Should use TypeGroupNames type instead of hardcode string

**DisplayName** & **Description**: Will be defined in `src/Ericsson.Website/Resources/LanguageFiles/ContentTypeNames.xml`. ex:



### 2. Add Localization

File: `src/Ericsson.Website/Resources/LanguageFiles/ContentTypeNames.xml`

```xml
<{BlockName}Block>
<name>{Block name}</name>
<description>{Block description}</name>
</{BlockName}Block>
```

File: `src/Ericsson.Website/Resources/LanguageFiles/PropertyNames.xml`

```xml
<heading>Heading</heading>
<body>Body Text</body>
```

The resource key for the content type must match the C# class name exactly.

### 3. Create the Razor View

File: `src/Ericsson.Website/Views/Shared/Blocks/{BlockName}Block/Index.cshtml`

```razor
@model Ericsson.Core.Models.Blocks.{BlockName}Block

<div>
    @if (!string.IsNullOrEmpty(Model.Heading))
    {
        <h2>@Model.Heading</h2>
    }
    @Html.PropertyFor(m => m.Body)
</div>
```

## Step-by-Step: Adding a Page Type

### 1. Create the Page Class

File: `src/Ericsson.Core/Models/Pages/{PageName}Page.cs`

```csharp
using EPiServer.Core;
using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Pages;

[ContentType(
    DisplayName = "{Page Display Name}",
    GUID = "{generate-a-fresh-guid-here}",
    GroupName = "Content")]
public class {PageName}Page : PageData
{
    [Display(Name = "Preamble", Order = 10, GroupName = SystemTabNames.Content)]
    public virtual string Preamble { get; set; }

    [Display(Name = "Main Content", Order = 20, GroupName = SystemTabNames.Content)]
    public virtual XhtmlString MainBody { get; set; }

    [Display(Name = "Related Items", Order = 30, GroupName = SystemTabNames.Content)]
    [AllowedTypes(typeof({BlockName}Block))]
    public virtual ContentArea RelatedItems { get; set; }
}
```

### 2. Create the Controller

File: `src/Ericsson.Website/Controllers/Pages/{PageName}PageController.cs`

```csharp
using EPiServer.Web.Mvc;
using Ericsson.Core.Models.Pages;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Pages;

public class {PageName}PageController : PageController<{PageName}Page>
{
    public IActionResult Index({PageName}Page currentPage)
    {
        return View(currentPage);
    }
}
```

### 3. Create the Razor View

File: `src/Ericsson.Website/Views/Pages/{PageName}Page/Index.cshtml`

```razor
@model Ericsson.Core.Models.Pages.{PageName}Page

@{
    Layout = "~/Views/Shared/_Layout.cshtml";
    ViewData["Title"] = Model.Name;
}

<div class="{page-name}">
    @if (!string.IsNullOrEmpty(Model.Preamble))
    {
        <p class="preamble">@Model.Preamble</p>
    }
    @Html.PropertyFor(m => m.MainBody)
    @Html.PropertyFor(m => m.RelatedItems)
</div>
```

### 4. Add Localization (same as block)

```xml
<!-- ContentTypeNames.xml -->
<{PageName}Page>
<name>{Page Display Name}</name>
<description>{page Description}</description>
</{PageName}Page>
```

## Common Property Types

| C# Type | CMS Editor | Notes |
|---------|-----------|-------|
| `string` | Text box | Plain text |
| `XhtmlString` | TinyMCE rich text editor | HTML content |
| `ContentReference` | Content picker | Single content item |
| `ContentArea` | Drag-drop area | Multiple blocks |
| `bool` | Checkbox | True/false toggle |
| `int`, `double` | Number field | |
| `DateTime` | Date picker | |
| `IList<string>` | String list | Comma-separated values |
| `Url` | URL field | External links |

## Display Attributes

```csharp
[Display(
    Name = "Property Label",        // shown in CMS editor
    Description = "Help text",      // shown as tooltip
    GroupName = SystemTabNames.Content,  // which tab
    Order = 10)]                    // sort order within tab
```

Available `GroupName` values: `SystemTabNames.Content`, `SystemTabNames.Settings`, `"SEO"`, or any custom string.

## Common Mistakes

| Mistake | Fix |
|---------|-----|
| Property not `virtual` | Always `virtual` — no exceptions |
| Duplicate GUID | Generate a fresh GUID for every new type |
| ContentTypeNames.xml key doesn't match class name | Key must be the exact C# class name |
| Missing controller for page type | Every page type needs a `PageController<T>` |
| Logic in content type class | Content types are data holders only; logic goes in services |
| Properties that should be `[Ignore]`d | Add `[Ignore]` to scaffolded properties you don't want in the CMS |

## Related

- [Ericsson.Core module](../modules/core.md)
- [Ericsson.Website module](../modules/website.md)
- [copilot-instructions.md](../../.github/copilot-instructions.md) — localization resource conventions
