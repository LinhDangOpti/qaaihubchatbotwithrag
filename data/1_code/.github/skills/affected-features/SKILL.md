---
name: affected-features
description: 'Identify which user-facing features to QA test based on a ticket number or branch name. Use when: reviewing changes for a ticket, preparing a QA checklist, finding what features are affected by a branch or commit.'
argument-hint: '<ticket-number or branch-name>'
---

# Affected Features

Identifies all user-facing features that need QA testing based on the changed files in a ticket or branch.

## When to Use

- Preparing a QA checklist before release
- Reviewing what changed in a ticket or branch
- Finding which features need regression testing after a merge

## Procedure

### Step 1 — Resolve the Input

- Check if the user provided an argument after `/affected-features`
- If the argument is a pure number (e.g., `14203`), treat it as a ticket number
- If it contains slashes or letter-dashes (e.g., `features/Vuong/162/14203-desc`), treat as a branch name
- If no argument was given, detect current branch: `git branch --show-current`

### Step 2 — Find the Branch and Changed Files

**Case A — Ticket number provided:**
- Run: `git branch -a --list "*{ticketNumber}*"`
- If one or more branches found, prefer the most specific local branch; use `remotes/origin/{branch}` if only remote branches exist
- If NO branch found, search commit history: `git log --all --oneline --grep="{ticketNumber}" -10`
- If nothing found, report: "No branch or commit found for ticket {ticketNumber}" and stop

**Case B — Branch name provided or current branch detected:**
- Use the branch name directly

**For any resolved branch — get changed files:**
- First try: `git diff origin/main...{branch} --name-only`
- If that returns empty (branch already merged into main), run:
  `git log origin/main --oneline --grep="{ticketNumber or last-segment-of-branch-name}" -5`
  to find the merge commit, then: `git diff {mergeCommitHash}^1 {mergeCommitHash} --name-only`
- If still empty, report: "No file changes detected. The ticket may not exist, not be started, or may have been reverted."

**Multiple branches for the same ticket:**
- Diff each branch and union all changed files; note which branch each file came from

### Step 3 — Map Each Changed File to a User-Facing Feature

Apply the first matching rule to each file path. Extract feature names from path segments shown in `{braces}`.

| # | Pattern | Feature | Priority |
|---|---------|---------|----------|
| 1 | `tests/**` | No user-facing impact — omit | — |
| 2 | `src/Ericsson.Website/Extensions/ServiceCollectionExtensions.cs` | Dependency Injection / Application Startup | HIGH |
| 3 | `src/Ericsson.Website/Initialization/{ModuleName}.cs` | {ModuleName} — Application Startup Module | HIGH |
| 4 | `src/Ericsson.Configuration/**` | {filename} — Configuration | HIGH |
| 5 | `src/Ericsson.Infrastructure/**` | Data / Repository Layer — {entity} | HIGH |
| 6 | `src/Ericsson.Application.Contracts/{Feature}/**` | {Feature} — Service Contract / DTO | HIGH |
| 7 | `src/Ericsson.Shared/**`, `src/Ericsson.Abstractions/**`, `src/Ericsson.Models/**` | Shared / Cross-Cutting — {path} | HIGH (interface/base), MEDIUM (utility) |
| 8 | `src/Ericsson.Core/Models/Pages/{Name}Page.cs` | {Name} Page — CMS Content Type | MEDIUM |
| 9 | `src/Ericsson.Core/Models/Blocks/{Name}Block.cs` | {Name} Block — CMS Content Type | MEDIUM |
| 10 | `src/Ericsson.Website/Controllers/Pages/{Name}PageController.cs` | {Name} Page — Page Rendering | MEDIUM |
| 11 | `src/Ericsson.Website/Controllers/Blocks/{Name}BlockComponent.cs` | {Name} Block — Block Rendering | MEDIUM |
| 12 | `src/Ericsson.Website/Components/{Name}ViewComponent.cs` | {Name} — View Component | MEDIUM |
| 13 | `src/Ericsson.Website/WebAPI/Controllers/{Feature}/**` | {Feature} — REST API Endpoint | MEDIUM |
| 14 | `src/Ericsson.Website/Plugins/{PluginName}/**` | {PluginName} — CMS Admin Plugin | MEDIUM |
| 15 | `src/Ericsson.Website/CmsEditorPlugins/**` | CMS Editor UI Extensions | MEDIUM |
| 16 | `src/Ericsson.Application/{Feature}/**` | {Feature} — Application Service | MEDIUM |
| 17 | `src/Ericsson.Core/Business/EPiForms/**` | EpiServer Forms — Form Processing | MEDIUM |
| 18 | `src/Ericsson.Core/Business/**` | Core Business Logic — {subfolder} | MEDIUM |
| 19 | `**/Schedulers/**`, `**/ScheduledJobs/**` | {job name} — Scheduled Job | MEDIUM |
| 20 | `src/Ericsson.GSTSearch/**` | GST Site Search | MEDIUM |
| 21 | `src/Ericsson.FindSearch/**` | Optimizely Find Search (legacy) | MEDIUM |
| 22 | `src/Ericsson.Website/Static/**` | Frontend — Website UI | MEDIUM |
| 23 | `src/Ericsson.Website/wwwroot/ClientResources/**` | CMS Editor — Client-Side Scripts/Styles | MEDIUM |
| 24 | *(catch-all)* | Note path and flag for developer clarification | MEDIUM |

**How to test each rule:**

- **Rules 2–3 (Startup/DI):** Restart the application. Verify all pages load, no startup exceptions, CMS admin loads.
- **Rule 4 (Config):** After deployment, verify the configured feature behaves correctly. Check appsettings for the relevant section.
- **Rule 5 (Infrastructure):** Verify all database-backed operations for the entity (create, read, update, delete as applicable).
- **Rule 6 (App Contracts):** Test every feature that calls this service. Any consumer of this interface needs regression testing.
- **Rule 7 (Shared):** Identify consumers via /find-usage. Test all features that use the changed type.
- **Rules 8–9 (CMS Content Types):** Open CMS editor → create/edit the content type → verify properties save correctly → view published on website.
- **Rules 10–12 (Controllers/Components):** Navigate to pages using the component. Verify page loads, data displays, no errors.
- **Rule 13 (REST API):** Test the endpoint via DevTools Network tab or Postman. Also test the front-end feature consuming this API.
- **Rule 14 (CMS Plugin):** Log into CMS admin → navigate to the plugin → verify it loads and all functionality works.
- **Rule 15 (CMS Editor):** Open CMS editor, edit a page. Verify toolbar/UI enhancements work.
- **Rule 16 (App Service):** Exercise any user-facing feature depending on this service. Use /find-usage to locate controllers.
- **Rule 17 (EPiForms):** Submit a form. Verify data captured, confirmation/redirect works, email notifications sent.
- **Rule 18 (Core Business):** Identify what feature uses this logic, test that feature end-to-end.
- **Rule 19 (Scheduled Jobs):** CMS admin → Admin > Scheduled Jobs → run manually → verify completes without errors.
- **Rules 20–21 (Search):** Use site search, verify results appear. Check listing pages with Find filters.
- **Rule 22 (Frontend):** Visit pages using the changed component/script. Check browser console for JS errors.
- **Rule 23 (CMS Client Resources):** Open CMS editor, verify UI loads without JS errors. Test affected editor interactions.

### Step 4 — Consolidate and Deduplicate

- Merge multiple files mapping to the same feature into one checklist item
- If both Application.Contracts AND Application changed for the same feature, list once at HIGH priority
- If a Plugin has both backend and frontend files changed, treat as one plugin checklist item

### Step 5 — Generate the Testing Report

Output a structured report in this exact format:

```
## Affected Features Report — [Ticket #{number} | Branch: {branch}]

**Branch:** {branch-name}
**Status:** [Active branch | Merged into main]
**Changed files:** {count}

---

### HIGH Priority — Test These First
- [ ] **{Feature Name}**
      Files: `{file1}`, `{file2}`
      What changed: {1-2 sentence plain-English summary of what the code does}
      How to test: {Specific, actionable steps a tester can follow without reading code. Include URLs.}
      Environment: https://test.wcm.ericsson.net [+ /episerver/cms if CMS work]

### MEDIUM Priority
- [ ] **{Feature Name}**
      Files: `{file}`
      What changed: {summary}
      How to test: {steps}
      Environment: {url}

### No User-Facing Impact
- `{file}` — test file only

---
### Quick Reference
- Website: https://test.wcm.ericsson.net
- CMS admin: https://test.wcm.ericsson.net/episerver/cms
- Scheduled jobs: https://test.wcm.ericsson.net/episerver/cms#/scheduled-jobs
```

**Field rules:**
- **What changed** — describe the purpose/behavior of the code, not the code itself (plain English)
- **How to test** — specific step-by-step actions (click here, type this, verify that); include URLs, menu paths, field names
- If the change is in a shared component, note which pages/features are most likely to show the effect

### Step 6 — Handle Edge Cases

- **Multiple branches for same ticket:** Union all changed files, note source branch per file
- **Already-merged ticket:** Note "Merged into main" in status, use merge commit diff
- **No changes found:** "No file changes detected for this ticket/branch. Possible reasons: not yet started, rebased, or reverted."
- **Current branch has no diff vs main:** "Current branch has no changes compared to origin/main. Are you on a feature branch?"
- **Only test files changed:** "This ticket only modified test files. No user-facing features require QA verification."
