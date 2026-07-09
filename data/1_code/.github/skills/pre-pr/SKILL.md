---
name: pre-pr
description: 'Run complete pre-PR validation checklist for the Ericsson project. Use when: preparing a branch for pull request, checking build and tests pass, verifying code quality and layer rules before submitting for review.'
---

# Pre-PR Validation

Runs the complete pre-PR checklist — build, tests, code quality, and architecture rules — before submitting a pull request.

## When to Use

- Before opening a pull request
- After finishing a feature to verify nothing is broken
- To catch layer violations or CMS convention issues early

## Procedure

### Step 1 — Git Status Check

- Show current branch name
- List all modified, staged, and untracked files
- Verify we're not on `main` branch

### Step 2 — Build Validation

- Run `dotnet build --configuration Release`
- Report any build errors or warnings

### Step 3 — Test Suite

- Run backend tests: `dotnet test --configuration Release`
- Run frontend tests: `cd src/Ericsson.Website/Static && npm run test`
- Report pass/fail count and any failures

### Step 4 — Code Quality Checks

Search changed files for:
- Commented-out code blocks (`//` or `/* */`)
- Debug/console statements (`Console.WriteLine`, `console.log`, `debugger`)
- TODO/FIXME comments added in this branch
- Hardcoded credentials or API keys

### Step 5 — Layer Dependency Validation

- Check that `Ericsson.Application.Contracts` doesn't reference:
  - Optimizely types (`IContent`, `ContentReference`, `*Page`, `*Block`)
  - Web types (`IFormFile`, `HttpContext`, `Stream`)
- Verify `Ericsson.Application` doesn't reference `Ericsson.Website`

### Step 6 — Optimizely CMS Conventions

- Verify all public properties on page/block classes are marked `virtual`
- Verify async service methods end with `Async`

### Step 7 — Generate Summary

- List all changed files with line counts
- Summarize the nature of changes (feature, bugfix, refactor)
- Provide a suggested PR title and description
- Flag any blockers or warnings

Use ✅ for passing checks and ❌ for failures. End with a clear **READY FOR PR** or **BLOCKERS FOUND** status.
