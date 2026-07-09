# AI Working Guide for Ericsson.Website

This guide explains how to use repository instructions and agent skills, and how to configure the `.vscode` folder for efficient work with GitHub Copilot Chat and Azure DevOps MCP.

## 1. Repository AI Configuration Structure

### 1.1. `.github/copilot-instructions.md`

This is the main instruction file for Copilot when working in this repository.

The current guidance focuses on:

- Prioritizing Azure DevOps MCP for questions related to work items, pull requests, pipelines, commits, backlog, and sprint data
- Providing concise, technical answers that stay aligned with repository context
- Giving a short implementation plan before making major code changes
- Explicitly stating what still needs to be inspected instead of making assumptions
- Keeping answers and code comments in English

### 1.2. `.github/copilot-commit-instructions.md`

This file contains dedicated instructions for generating commit messages. It is mapped in `.vscode/settings.json`.

### 1.3. `.github/skills/*/SKILL.md`

This repository uses skill-based workflows instead of prompt files.

Current skill set:

- `.github/skills/create-branch/SKILL.md`
- `.github/skills/plan-fe-subtasks/SKILL.md`
- `.github/skills/create-sprint-pr/SKILL.md`
- `.github/skills/review-ado-pr/SKILL.md`
- `.github/skills/create-fe-unit-test/SKILL.md`
- `.github/skills/generate-readme/SKILL.md`

These skills standardize recurring workflows for branch creation, frontend planning, sprint PR handling, PR review, frontend test creation, and README generation.

## 2. Using Skills in VS Code

### 2.1. How to Use Skills

In Copilot Chat, describe the workflow intent and provide required inputs so the matching skill can be applied.

Typical examples:

1. Ask to create a branch from an Azure DevOps ticket (for example, ticket `1234`).
2. Ask to plan FE subtasks for a ticket and assign to the authenticated Azure DevOps identity.
3. Ask to create a sprint PR from the current branch to the configured sprint branch.
4. Ask to review an Azure DevOps PR by PR ID.
5. Ask to generate FE unit tests for a JS/TS source file under `Static/js`.

Important notes:

- Provide complete context, such as work item ID, PR ID, target folder, scope of change, and constraints.
- If the task depends on Azure DevOps data, prefer MCP-backed retrieval over assumptions.
- Keep operational workflow logic inside skills; keep broad behavior in instruction files.

### 2.2. When to Use Skills vs Instructions

- Use `instruction` files to define long-term, repository-wide agent behavior.
- Use `skills` for reusable operational workflows with structured inputs and outputs.

Practical rule:

- Fixed team rules belong in `copilot-instructions.md`.
- Repeatable task playbooks belong in `.github/skills/*/SKILL.md`.

## 3. Creating the `.vscode` Folder

If the repository does not already contain a `.vscode` folder, create it at the project root:

```powershell
New-Item -ItemType Directory -Path .vscode -Force
```

In this repository, the `.vscode` folder already exists and currently includes:

- `.vscode/settings.json`
- `.vscode/mcp.json`

## 4. Configuring `.vscode/settings.json`

The purpose of this file is to map instructions used for commit message generation.

Current configuration:

```json
{
  "github.copilot.chat.commitMessageGeneration.instructions": [
    {
      "file": ".github/copilot-commit-instructions.md"
    }
  ]
}
```

Optional team-level improvements:

- Enable automatic formatting and linting for the current .NET and JavaScript stack
- Standardize line endings and file encoding
- Configure spell check dictionaries for domain-specific terms such as Ericsson and Episerver

## 5. Configuring `.vscode/mcp.json`

The purpose of this file is to declare the Azure DevOps MCP server so Copilot Chat can retrieve ADO data.

Current configuration:

```json
{
  "inputs": [
    {
      "id": "ado_org",
      "type": "promptString",
      "description": "Azure DevOps organization name (e.g. 'contoso')"
    }
  ],
  "servers": {
    "ado": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "@azure-devops/mcp", "${input:ado_org}"]
    }
  }
}
```

Requirements for reliable usage:

- Node.js and npm/npx must be installed
- Azure DevOps authentication must be configured according to MCP requirements
- The network must allow access to Azure DevOps

## 6. Additional Recommended `.vscode` Files

### 6.1. `.vscode/extensions.json`

Recommended extensions for the team:

```json
{
  "recommendations": [
    "github.copilot",
    "github.copilot-chat",
    "ms-dotnettools.csharp",
    "ms-azuretools.vscode-docker"
  ]
}
```

### 6.2. `.vscode/tasks.json`

Use this file to define shared build, run, and test commands for the team.

Example:

```json
{
  "version": "2.0.0",
  "tasks": [
    {
      "label": "build-web",
      "type": "shell",
      "command": "dotnet",
      "args": ["build", "Ericsson.Website.sln"],
      "group": "build",
      "problemMatcher": "$msCompile"
    }
  ]
}
```

## 7. Recommended Team Workflow

1. Put shared team rules into `.github/copilot-instructions.md`.
2. Maintain operational workflows in `.github/skills/*/SKILL.md`.
3. Map commit instructions in `.vscode/settings.json`.
4. Configure `.vscode/mcp.json` to enable Azure DevOps data access through MCP.
5. Add `extensions.json` and `tasks.json` to standardize the development environment.
6. Review and update instructions and skills regularly based on actual project usage.

## 8. Quick Checklist

- [ ] `.github/copilot-instructions.md`
- [ ] `.github/copilot-commit-instructions.md`
- [ ] `.github/skills/*/SKILL.md` for key workflows
- [ ] `.vscode/settings.json` with commit instruction mapping
- [ ] `.vscode/mcp.json` with Azure DevOps MCP configuration
- [ ] Optional: `.vscode/extensions.json` and `.vscode/tasks.json`

## 9. Optional Split

If needed, this document can be split into:

- `README.skills.md` for skill-related guidance only
- `README.vscode.md` for `.vscode` configuration only

This can make maintenance easier by separating content by responsibility.
