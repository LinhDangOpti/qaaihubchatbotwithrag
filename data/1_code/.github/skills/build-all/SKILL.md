---
name: build-all
description: 'Perform a clean build of the entire Ericsson solution — frontend and backend. Use when: verifying the solution builds from scratch, checking for compile errors after a merge, building before deployment or a PR.'
---

# Build All

Performs a clean build of the entire Ericsson solution — NuGet restore, .NET backend build, npm install, and frontend asset build.

## When to Use

- Verifying the solution compiles cleanly from scratch
- Checking for errors after pulling changes or resolving merge conflicts
- Building before creating a PR or deploying

## Procedure

### Step 1 — Clean Previous Builds

```bash
dotnet clean
```

Also clear frontend build artifacts in `src/Ericsson.Website/Static/dist` if present.

### Step 2 — Backend Build

```bash
dotnet restore
dotnet build --configuration Release
```

Report build time and any warnings or errors.

### Step 3 — Frontend Build

```bash
cd src/Ericsson.Website/Static
npm ci
npm run build
```

Report build time and any errors.

### Step 4 — Verification

- Confirm build artifacts were created
- Report total build time
- Summarize any warnings or issues

End with a clear **BUILD SUCCESS** or **BUILD FAILED** status and suggested next steps.
