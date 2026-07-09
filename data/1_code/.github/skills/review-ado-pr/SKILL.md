---
name: review-ado-pr
description: Review an Azure DevOps pull request by PR id
argument-hint: prId=1234
---

Review an Azure DevOps pull request using the PR id.

Input:

- PR id: ${input:prId:Azure DevOps pull request id}

Primary goal:

- Produce a practical code review for the PR.
- Focus on correctness, regression risk, architecture fit, maintainability, performance, security, and test gaps.
- Prefer actionable findings over generic praise.

Instructions:

1. Use available Azure DevOps tools to fetch the pull request by PR id.
2. Read PR metadata when available:
   - title
   - description
   - status
   - repository
   - source branch
   - target branch
   - created by
   - reviewers and votes
   - linked work items
3. Read the changed files and inspect the actual diff when available.
4. Read existing PR threads and comments when available, including:
   - thread status
   - file path
   - line context
   - unresolved vs resolved discussion
5. Infer the intent of the PR from:
   - PR title and description
   - branch names
   - linked work items
   - changed code
6. Review the PR with these priorities:
   - bugs or broken logic
   - missing edge-case handling
   - incorrect state management or async handling
   - API contract mismatch
   - bad error handling
   - performance issues
   - security concerns
   - accessibility issues for UI code
   - missing tests or weak test coverage
   - maintainability and readability concerns
7. Avoid low-value comments about style unless they affect clarity or correctness.
8. Do not invent issues when evidence is weak. Mark uncertain findings clearly.
9. Distinguish between:
   - blocking issues
   - non-blocking suggestions
   - clarifying questions
10. If the available tools support posting comments to Azure DevOps:

- propose concise review comments first
- do not post automatically unless explicitly asked

11. Return the review in this structure:

Output format:

- PR summary
  - id
  - title
  - repository
  - source -> target
  - status
- Risk assessment
  - low / medium / high
  - why
- Findings
  - Blocking
  - Suggestions
  - Questions
- File-level notes
  - file path
  - issue or suggestion
  - rationale
- Existing discussion check
  - unresolved threads worth attention
  - repeated concerns already mentioned
- Recommended decision
  - approve / comment / request changes
  - short reason

Rules:

- Base findings on the actual PR contents whenever possible.
- Prefer evidence from code diff and PR discussion over assumptions.
- If diff access is unavailable, say that clearly and limit the review to metadata and discussion.
- If thread access is unavailable, say that clearly.
- Keep comments specific and reviewer-like, not essay-like.
