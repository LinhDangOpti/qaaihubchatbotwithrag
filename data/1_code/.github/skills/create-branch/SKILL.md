---
name: create-branch
description: Create a git branch from an Azure DevOps ticket number
argument-hint: ticketNumber=1234
---

Create a git branch from an Azure DevOps work item.

Input:

- ticket number: ${input:ticketNumber:Azure DevOps ticket number}

Steps:

1. Use the Azure DevOps MCP tools to get the work item details by ID = ticket number.
2. Read the title from `System.Title`.
3. Create a slug from the title:
   - lowercase
   - remove accents/diacritics
   - replace non-alphanumeric characters with `-`
   - collapse repeated `-`
   - trim leading/trailing `-`
4. Build branch name in this exact format:
   `features/{ticketNumber}-{slug}`
5. Check whether the current folder is a git repository.
6. Check whether the branch already exists.
7. If it does not exist, create and switch to it.
8. Return:
   - ticket number
   - ticket title
   - branch name

Rules:

- Do not invent the ticket title.
- Stop if the work item does not exist.
- If the branch already exists, report that clearly.
