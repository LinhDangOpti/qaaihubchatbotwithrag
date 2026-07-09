---
name: frontend-dev
description: 'Set up the frontend development environment with watch mode for active CSS/JS development. Use when: starting frontend work, setting up SCSS or JavaScript watch mode, installing npm dependencies, beginning UI development on the Ericsson website.'
---

# Frontend Development Setup

Sets up the frontend development environment and starts watch mode for active SCSS/JS development.

## When to Use

- Starting a frontend development session
- Setting up watch mode for CSS or JavaScript changes
- After a fresh clone or when `node_modules` is missing

## Procedure

### Step 1 — Environment Check

- Verify Node.js version matches `.node-version` file (22.x): `node --version`
- Confirm `npm` is available
- Confirm the working directory contains `src/Ericsson.Website/Static`

### Step 2 — Install Dependencies

```bash
cd src/Ericsson.Website/Static
npm ci
```

Report any dependency warnings.

### Step 3 — Start Watch Mode

Ask the user which watch mode to start (default: `watch-sass` for CSS work):

| Command | Watches |
|---------|---------|
| `npm run watch` | All (SCSS + JS) |
| `npm run watch-sass` | SCSS only |
| `npm run watch-non-requirejs` | Modern JS modules |
| `npm run watch-requirejs` | Legacy Webpack/requirejs modules |

Start the selected watch mode as a background process and report the task ID.

### Step 4 — Development Guidance

Build system overview:
- **SCSS** → processed by `build-scss.ts`
- **Modern modules** → bundled by Vite
- **Legacy modules** → bundled by Webpack (requirejs)

> Prefer dynamic `import()` over requirejs for all new code.

Site runs at **https://epinet5.local**

### Step 5 — Provide Status

- Confirm watch mode is running and show the process/task ID
- Explain how to stop it
- Confirm ready for development
