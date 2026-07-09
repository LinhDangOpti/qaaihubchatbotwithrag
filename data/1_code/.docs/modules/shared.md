# Ericsson.Shared Module

## Purpose

`Ericsson.Shared` is the lowest-level utility library in the solution. It is the **canonical home for all constants, enums, extensions, helpers** that are used across multiple projects. Any constant or enum that needs to be referenced by more than one project must live here rather than in `Ericsson.Core` or `Ericsson.Website`, unless it is specific to that project alone.

## Location

```text
src/Ericsson.Shared/
```

## Structure

```text
Ericsson.Shared/
├── Constants.cs          # Cross-project string/value constants
├── MimeTypes.cs          # MIME type string helpers
└── Enums/
    └── FileExtension.cs  # File extension enum
```

## Key Contents

### Constants (`namespace Ericsson.Shared`)

`Constants.cs` — a `static partial class` so individual projects can extend it without modifying this file:

### Enums (`namespace Ericsson.Shared.Enums`)

| Enum | Members | Description |
| --- | --- | --- |
| `FileExtension` | `Txt`, `Csv` | Supported file extensions for exports/imports |

### MimeTypes (`namespace Ericsson.Shared`)

Static helper class exposing MIME type strings:

| Property | Value |
| --- | --- |
| `Xlsx` | `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet` |

## Who Depends on This Module

All other Ericsson projects depend on `Ericsson.Shared` for common constants and enums. This is the foundational module that has no dependencies on any other Ericsson project.

## Rules for Adding New Constants and Enums

- **Add here** if the constant or enum will be used by two or more projects.
- **Add to the consuming project** only if it is truly specific to that project and will never be needed elsewhere.
- Extend `Constants` using the `partial` class pattern — add a new file in this project with `public static partial class Constants { ... }` to keep related constants grouped without editing the base file.
- For single string values prefer stored in `Constants.cs`.
- For set of related string values, create a new static class for them (like `MimeTypes.cs`).
- Prefer enums over magic strings for values that have a fixed set of options.
