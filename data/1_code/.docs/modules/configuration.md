# Ericsson.Configuration (`src/Ericsson.Configuration/`)

> Strongly-typed configuration classes — each class maps to a section in `appsettings.json` and is available via dependency injection.

## Purpose in the Architecture

Configuration classes provide a clean, typed interface to `appsettings.json` settings. They eliminate magic strings and make settings visible to the type system. Any layer can depend on this project.

## The 24 Configuration Classes

| Class | appsettings section | Purpose |
|-------|-------------------|---------|
| `AiAssistantConfiguration` | `AiAssistant` | AI provider, model, API key, temperature |
| `AppSettings` | root | Aggregation point — binds all config sections |
| `AssetsConfiguration` | `Assets` | CDN asset URL base paths |
| `ChatbotConfiguration` | `Chatbot` | Chatbot-specific settings |
| `CisionConfiguration` | `Cision` | Cision press release API |
| `CloudflareConfiguration` | `Cloudflare` | Cloudflare zone and API settings |
| `CmsEditorPluginConfig` | `CmsEditorPlugin` | Editor plugin options |
| `EbusinessConfiguration` | `Ebusiness` | eBusiness portal integration |
| `EridocConfiguration` | `Eridoc` | Eridoc document service |
| `GeneralConfiguration` | `General` | Site-wide general settings |
| `GraphConfiguration` | `Graph` | Optimizely Graph API settings |
| `MarketplaceConfiguration` | `Marketplace` | Marketplace integration |
| `PcatConfiguration` | `Pcat` | Product catalog API |
| `QbankApiServiceConfiguration` | `QbankApi` | QBank media service |
| `UtmConfiguration` | `Utm` | UTM tracking parameters |
| + nested classes | see `Authentication/`, `CachingRules/`, `Global/`, `Kaltura/`, `ResponsiveImages/`, `Search/`, `SsoSettings/` |

## Pattern: How Configuration Classes Work

All configuration classes follow the same pattern:

```csharp
public class {Name}Configuration
{
    private const string SectionName = "{Name}";

    public {Name}Configuration(IConfiguration configuration)
    {
        configuration.GetSection(SectionName).Bind(this);
    }

    public string SomeProperty { get; set; } = "default";
    public int SomeNumber { get; set; } = 42;
}
```

They are registered as **singletons**:
```csharp
services.AddSingleton<{Name}Configuration>();
```

## How to Add a New Configuration Class

1. Create `src/Ericsson.Configuration/{Name}Configuration.cs` following the pattern above
2. Add the corresponding section to `appsettings.json` and `appsettings.Development.json`
3. Register as singleton in `ServiceCollectionExtensions.cs` in Website
4. Inject via constructor in any service that needs it

**Do not** add free-form string settings to an existing general configuration class — create a focused class with its own `SectionName`.

## What Belongs Here

- Strongly-typed configuration classes
- Configuration section binding logic
- Default values for configuration properties

## What Does NOT Belong Here

- Business logic
- Environment-specific values (those go in `appsettings.{Environment}.json`)
- Secrets (use user secrets locally, Azure Key Vault in production)

## Related Docs

- [add-service.md](../how-to/add-service.md) — includes "add configuration" step
