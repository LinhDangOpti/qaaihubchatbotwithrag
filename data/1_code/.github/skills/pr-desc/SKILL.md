---
name: pr-description
description: 'Generate a comprehensive PR title and description from branch changes. Use when: writing a pull request description, summarizing changes for review, creating a PR with gh CLI, documenting what changed and why.'
---

# PR Description Generator

Analyzes branch changes and generates a well-structured pull request title and description.

## When to Use

- Before opening a pull request
- When you need to summarize changes for reviewers
- To generate the `gh pr create` command with a complete description

## Procedure

### Step 1 — Analyze Changes

- Get current branch name
- Run `git diff main...HEAD --stat` to see changed files
- Run `git log main..HEAD --oneline` to see commits
- Read the actual changes in key files

### Step 2 — Classify the PR

- Determine PR type: Feature, Bug Fix, Refactor, Chore, Docs
- Identify affected layers/projects:
  - Frontend (`Static/`, `Views/`, `Components/`)
  - Backend Services (`Application/`, `Core/`)
  - Infrastructure (Database, Repositories, External APIs)
  - CMS (Content Types, Blocks, Pages, Forms)
  - Configuration
- Extract ticket number from branch name if present (e.g., `features/Vuong/162/14203-desc` → `#14203`)

### Step 3 — Generate PR Title

Format: `[type]: brief description (max 70 chars)`

Examples:
- `feat: add customer preference management service`
- `fix: resolve form submission label issue for select fields`
- `refactor: migrate Core services to Application layer`
- `feat: #14203 - add location form submission handling`

### Step 4 — Generate PR Description

Use this template:

```markdown
## Summary
[2-3 bullet points describing WHAT changed and WHY]

## Changes
- Frontend: [changes]
- Backend: [changes]
- Database: [changes if any]

## Technical Details
[Important implementation notes, architectural decisions, or trade-offs]

## Testing
- [ ] All backend tests pass (`dotnet test`)
- [ ] All frontend tests pass (`npm run test`)
- [ ] Manually tested in browser at https://epinet5.local
- [ ] Tested [specific scenarios based on changes]

## Review Focus
[Guide reviewers on what to pay attention to]

## Related
[Link to ticket, related PRs, or documentation]
```

### Step 5 — Add Relevant Checklist Items

Based on changes, include applicable items:
- `[ ] Layer dependencies respected` — if service/application changes
- `[ ] DTOs properly structured` — if contract changes
- `[ ] Localization resources added` — if CMS changes
- `[ ] Virtual properties on pages/blocks` — if content types changed
- `[ ] Security considerations reviewed`
- `[ ] Performance impact considered`

### Step 6 — Output

- PR title on its own line
- Full PR description in markdown
- Suggested `gh` CLI command:
  ```bash
  gh pr create --title "..." --body "..." --base main
  ```

Focus on WHY over WHAT — the code shows what changed.
