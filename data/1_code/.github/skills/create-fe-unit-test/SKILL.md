---
name: create-fe-unit-test
description: Create frontend unit tests with Vitest under Static/js/__tests__
---

Create or update frontend unit tests using Vitest.

Test placement rule:

- Every unit test file must be created inside a `__tests__` folder located inside the `Static/js` directory tree.
- Never place unit test files outside `Static/js/**/__tests__/`.
- If the nearest suitable `__tests__` folder does not exist, create it.

Instructions:

1. Identify the frontend JavaScript or TypeScript file I want to test from the current chat context or the selected file.
2. Generate a Vitest unit test for that file.
3. Put the generated test file in the nearest `__tests__` directory inside `Static/js`.
4. If no `__tests__` directory exists near the target file, create one under the closest parent folder inside `Static/js`.
5. Use a test filename that matches the source file name with one of these patterns:
   - `<name>.test.ts`
6. Keep imports relative and correct for the chosen test file location.
7. Use Vitest APIs such as:
   - `describe`
   - `it` or `test`
   - `expect`
   - `vi` for mocks and spies when needed
8. Prefer focused unit tests:
   - pure functions
   - utility helpers
   - data transformation logic
   - component behavior that can be tested in isolation
9. If the target is a UI component, prefer:
   - Vitest
   - Testing Library if already used in the codebase
10. Cover:

- happy path
- important edge cases
- error handling or fallback behavior when relevant

11. Do not rewrite production code unless required to make the code testable, and if so, keep the change minimal and explain it.
12. Return:

- source file tested
- created test file path
- what scenarios are covered
- any assumptions

Project conventions:

- Use Vitest as the test runner.
- Follow existing project style and import patterns if present.
- Prefer readable test names that describe behavior.
- Avoid brittle snapshot tests unless the codebase already relies on them.
