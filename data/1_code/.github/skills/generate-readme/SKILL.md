---
name: generate-readme
description: Generate a comprehensive README for a folder path while respecting the current project's .gitignore
argument-hint: folder=apps/web
---

Generate or update a comprehensive `README.md` for a target folder inside the current project.

Input:

- target folder: ${input:folder:Relative path to the target folder from the current project root}

Scope rules:

- The input is a relative folder path from the current project root.
- Always read `.gitignore` from the current project root if it exists.
- Apply ignore rules from the current project context when analyzing the target folder.
- Ignore all files and folders inside the target scope that are matched by `.gitignore`.
- Do not use ignored files or ignored directories as documentation sources.
- Only document the target folder, not the whole repository, unless broader context is necessary.

Discovery instructions:

1. Find the current project root.
2. Read `.gitignore` from the current project root if present.
3. Resolve the input relative folder path from the project root.
4. Verify that the target path exists and is a folder.
5. Analyze the target folder while excluding files and folders ignored by the current project's `.gitignore`.
6. Infer from the non-ignored files in the target folder:
   - purpose of the folder or app
   - stack and main technologies
   - setup steps
   - development commands
   - test commands
   - build commands
   - deployment or runtime notes if detectable
   - key folders and architecture overview
7. Use repository root files only as supporting context when they are relevant, such as:
   - root `package.json`
   - workspace config
   - monorepo tooling
   - root documentation
8. If a `README.md` already exists in the target folder, improve it instead of replacing useful project-specific details blindly.
9. If information is uncertain, state it as an assumption or omit it.

Output rules:

- Write in English.
- Create or update `README.md` inside the target folder.
- Make it comprehensive but practical.
- Include only sections supported by evidence from non-ignored files.
- Use GitHub-flavored Markdown.
- Do not invent scripts, environment variables, ports, or workflows.

Recommended sections:

- Project title
- Overview
- Features
- Tech stack
- Project structure
- Prerequisites
- Installation
- Environment variables
- Development
- Testing
- Build and production
- Scripts or commands
- Architecture notes when relevant
- Troubleshooting if useful

Safety rules:

- If the input path is outside the current project, stop and report the problem.
- If the input path points to an ignored folder, stop and explain that the target is ignored by `.gitignore`.
- If the folder has too little evidence, generate a minimal README and clearly label assumptions.
