---
name: plan-fe-subtasks
description: Plan frontend subtasks from an Azure DevOps ticket and assign them to the authenticated Azure DevOps user
argument-hint: ticketNumber=1234
---

Create a frontend implementation subtask plan from an Azure DevOps work item.

Input:

- ticket number: ${input:ticketNumber:Azure DevOps ticket number}

Identity rule:

- Do not use a hardcoded assignee name.
- Resolve the user identity that is currently authenticated with Azure DevOps in this session.
- Use that resolved identity as the assignee for every proposed subtask.
- Prefer the most stable identity value that the available Azure DevOps tools expose, such as authenticated user id, unique name, email, or display name.
- If the authenticated Azure DevOps identity cannot be resolved reliably, stop and report the problem instead of inventing an assignee.

Instructions:

1. Use any available Azure DevOps MCP tool to fetch the parent work item by ID.
2. Read these fields when available:
   - `System.Title`
   - `System.Description`
   - acceptance criteria or equivalent field
   - tags, area, iteration, and work item type
3. Analyze the ticket and identify the frontend scope only.
4. Propose a practical set of FE subtasks that an engineer can execute independently.
5. Prefer subtasks grouped by real delivery slices, such as:
   - UI structure and layout
   - data fetching and API wiring
   - form state and validation
   - loading, empty, and error states
   - permissions and conditional rendering
   - responsive behavior
   - testing
   - analytics, tracking, or observability hooks if relevant
6. Avoid backend-only or vague subtasks.
7. For each subtask, include:
   - short title
   - why it exists
   - expected output
   - dependencies if any
8. Return:
   - parent ticket summary
   - recommended FE subtasks
   - suggested implementation order

Rules:

- Focus only on frontend work.
- Do not invent requirements that conflict with the ticket.
- If the ticket is too vague, list assumptions explicitly.
- If there is no frontend impact, say so clearly.
