# Ericsson.GSTSearch (`src/Ericsson.GSTSearch/`)

> GST API search provider — the active search implementation. All new search features go here.

## Purpose in the Architecture

This project implements search functionality by calling the GST (Global Site Taxonomy) API. It is the active, maintained search provider. `Ericsson.FindSearch` is deprecated and being phased out.

## Structure

```
Ericsson.GSTSearch/
├── GstSearchProvider.cs        ← main provider (implements shared search interface)
├── ClickTrackController.cs     ← analytics tracking for clicked search results
├── Consts.cs                   ← API endpoint constants, config key names
├── HttpResponseMessageResult.cs ← IActionResult wrapper for proxied HTTP responses
├── Json/                       ← JSON serialization models for GST API request/response
└── Models/                     ← Typed models for search parameters and results
```

## Key Conventions

- The provider implements the shared search interface (resolving it from the same interface as FindSearch)
- All search parameters are typed in `Models/` — no free-form strings to the API
- JSON deserialization models in `Json/` mirror the GST API contract exactly
- `ClickTrackController` fires analytics events back to GST when users click results — do not skip this when adding new result types

## When to Extend This Project

- Adding new search filters or facets → update `Models/` and `GstSearchProvider.cs`
- Adding new result types → add deserialization models to `Json/`
- Changing analytics tracking → extend `ClickTrackController.cs`
- Configuration → add to `Ericsson.Configuration/Search/`

## What Belongs Here

- GST API client code
- Search request/response models
- Click tracking / analytics

## What Does NOT Belong Here

- Business logic unrelated to search
- Rendering (views stay in `Ericsson.Website/Views/DefaultSearchPage/`)
- Configuration classes (go in `Ericsson.Configuration/Search/`)

## Related Docs

- [features/search.md](../features/search.md) — full search architecture including provider selection
- [modules/find-search.md](./find-search.md) — deprecated provider (do not use for new work)
