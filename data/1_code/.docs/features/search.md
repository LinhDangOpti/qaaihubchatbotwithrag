# Search Feature

> Provides site-wide content search for ericsson.com, returning product pages, articles, and other content from two parallel providers.

## Current State: Two Providers

| Provider | Project | Status | Action |
|----------|---------|--------|--------|
| GST API | `Ericsson.GSTSearch` | **Active** | Use for all new search work |
| Optimizely Find | `Ericsson.FindSearch` | **Deprecated** | Do not add new features |

The active provider is selected by configuration. Both implement a shared interface. `Views/DefaultSearchPage/` renders results from either provider.

**When in doubt: use GSTSearch. Never touch FindSearch for new features.**

## GSTSearch — Active Provider

### Structure

```
src/Ericsson.GSTSearch/
├── GstSearchProvider.cs        ← main provider implementation
├── ClickTrackController.cs     ← analytics — tracks clicked results
├── Consts.cs                   ← constants (API endpoints, config keys)
├── HttpResponseMessageResult.cs ← action result wrapper
├── Json/                       ← JSON serialization models for GST API
└── Models/                     ← request/response models
```

### How It Works

1. User submits a search query at `/search` or the search widget
2. The shared search controller resolves `IGstSearchProvider` (or the active interface)
3. `GstSearchProvider` calls the GST API endpoint with the query and filter parameters
4. Results are deserialized from JSON and returned as a provider-agnostic result set
5. `Views/DefaultSearchPage/` renders the results
6. When a user clicks a result, `ClickTrackController` fires an analytics event back to GST

### Adding New Search Features

- New facets or filters: add to `Models/` and update `GstSearchProvider.cs`
- New result types: add to `Json/` deserialization models
- New analytics events: extend `ClickTrackController.cs`
- Configuration changes: update `Ericsson.Configuration/Search/` configuration classes

### Configuration

Search configuration lives in `src/Ericsson.Configuration/Search/`. Add new search settings here following the existing config class pattern. Bind in `AppSettings.cs`.

## FindSearch — Deprecated Provider

### Do Not Extend

`Ericsson.FindSearch` wraps the `EPiServer.Find` SDK, which has not been updated for CMS 13. The project has committed to migrating all search functionality to GST (and eventually Optimizely Graph). **Do not add new features or fix non-critical bugs in this project.**

The migration status is tracked in `Find-to-Graph-Migration-Audit.md` at the repository root.

### What Is Here (for reference only)

```
src/Ericsson.FindSearch/
└── EpiFindSearchProvider.cs    ← wraps Optimizely Find SDK (read-only reference)
```

## Search Views

Both providers share Razor views at:

```
src/Ericsson.Website/Views/DefaultSearchPage/
```

Changes to search result rendering go here. Do not create separate views for each provider.

## Related

- [Find-to-Graph-Migration-Audit.md](../../Find-to-Graph-Migration-Audit.md) — full migration tracking
- [GSTSearch module](../modules/gst-search.md)
- [FindSearch module](../modules/find-search.md)
