# GitHub Copilot Commit Message Instructions

## Required format

- Always use the Conventional Commits format: `type: #ticket-number - short description`
- Valid types: `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `chore`, `ci`, `build`
- Always place the ticket number at the beginning of the subject after the type, for example: `feat: #14323 - add user login`
- Use imperative mood, such as `add`, `fix`, `update`, `remove`, or `refactor`
- Keep the subject concise and clear
- Do not end the subject with a period

## Subject rules

- Choose the most accurate Conventional Commit type based on the staged changes
- Summarize only the meaningful change
- Prefer one-line subjects unless a body is necessary
- Keep wording specific and technical

## Body rules

- Add a body only when extra context is useful
- Explain what changed and why
- Use short bullet points when multiple changes are included
- Avoid repeating the subject line in the body

## Footer rules

- Add `BREAKING CHANGE:` only for incompatible changes

## Examples

```text
feat: #14323 - add user login flow
```

```text
fix: #14323 - handle websocket reconnect on timeout
```

```text
refactor: #14323 - simplify trace event mapping
```

```text
feat: #14323 - add user login flow

- Add login API integration
- Add form validation for email and password
- Update UI states for loading and error handling
```

## Important behavior

- If the ticket number is unknown, use the existing issue or ticket identifier from the branch name, task title, or commit context
- If no ticket number is available, ask for one or leave a placeholder in the same position: `feat: #TICKET - short description`
- Never omit the ticket position in the subject format
