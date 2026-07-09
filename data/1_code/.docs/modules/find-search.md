# Ericsson.FindSearch (`src/Ericsson.FindSearch/`)

> Optimizely Find search provider — **deprecated, do not add new features here**.

## Status: Deprecated

This project wraps the `EPiServer.Find` SDK. The `EPiServer.Find` package has not been updated for Optimizely CMS 13, and this project is being migrated to Optimizely Graph as part of the CMS 13 upgrade.

**All new search features go in `Ericsson.GSTSearch`.** Do not fix non-critical bugs here.

## Why It Still Exists

The migration from Find to Graph is tracked in `Find-to-Graph-Migration-Audit.md` at the repository root. The migration involves ~100 files and is being done in phases. Until the migration is complete, this project remains as the fallback search provider.

## Structure

```
Ericsson.FindSearch/
└── EpiFindSearchProvider.cs    ← single file: wraps Optimizely Find SDK
```

## If You Must Touch This File

- Only fix critical bugs that block production
- Make minimal, targeted changes
- Do not add new query methods or result types
- Check `Find-to-Graph-Migration-Audit.md` to understand if your change will be undone by the migration

## Related Docs

- [features/search.md](../features/search.md) — search architecture, which provider is active
- [Find-to-Graph-Migration-Audit.md](../../Find-to-Graph-Migration-Audit.md) — full migration plan
- [modules/gst-search.md](./gst-search.md) — the active provider to use instead
