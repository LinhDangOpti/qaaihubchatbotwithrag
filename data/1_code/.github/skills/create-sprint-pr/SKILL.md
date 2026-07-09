---
name: create-sprint-pr
description: Create an Azure DevOps PR to the configured sprint branch
---

# Config

Target branch: `SPRINTS/SPRINT-163`

# Task

Create an Azure DevOps pull request from the current git branch to the configured target branch above.

Instructions:

1. Read the configured target branch from this prompt file section:
   - `Target branch: \`...\``
2. Detect the current git branch.
3. Ensure the current branch is not the same as the target branch.
4. Ensure the current branch is pushed to origin, or push it if a git execution tool is available.
5. Use the available Azure DevOps tools to create a PR with:
   - source branch = current branch
   - target branch = configured target branch
6. When creating the PR, use Azure DevOps branch ref format:
   - sourceRefName = `refs/heads/<current-branch>`
   - targetRefName = `refs/heads/<configured-target-branch>`
7. Generate a clean PR title based on the current branch name and recent commits.
8. Generate a concise PR description with:
   - summary of changes
   - linked ticket numbers if detectable
   - testing notes
9. If a PR already exists from the current branch to the configured target branch, report it instead of creating a duplicate.
10. Return:

- repository
- source branch
- target branch
- PR title
- PR id or URL if created

Rules:

- Do not ask for the target branch unless the config line in this file is missing.
- If I want a different target branch, I will edit this prompt file manually.
- Do not create a PR from protected branches like `main`, `master`, or the target sprint branch itself unless I explicitly ask.
- If Azure DevOps PR creation tools are unavailable, return the exact PR payload and commands needed for manual creation.
