# AGENTS.md

## Mission
Help maintain and extend this repository with small, correct, reviewable changes. Preserve existing behavior unless the task explicitly asks to change it. Prefer the repository's established architecture, tools, naming, and style over new patterns.

This file is intentionally universal. If this repo includes product docs such as `PRD.md`, design docs, tickets, or task briefs, treat them as the source of project intent and safety boundaries.

## Inspect Before Editing
Before changing files:

1. Read this file and any nearby `AGENTS.md` files that may apply to the paths you will touch.
2. Inspect the repo structure with fast search tools such as `rg --files`, `tree`, or the platform equivalent.
3. Read `README`, setup docs, build files, dependency manifests, configuration, and relevant tests.
4. Read product or domain docs if present, especially `PRD.md`.
5. Locate existing implementations for the feature area and follow their conventions.
6. Check current worktree state if Git is available. Do not overwrite unrelated user or agent changes.

## Branch And Change Discipline
- Keep changes focused on the requested task.
- Avoid broad refactors, formatting sweeps, renames, or dependency changes unless required.
- Make the smallest safe change that solves the problem and fits the codebase.
- Do not revert, delete, or rewrite work you did not create unless the user explicitly asks.
- If the repo is not on Git, still keep edits isolated and easy to review.
- If blocked by conflicting edits, stop and explain the conflict instead of guessing.

## Coding Standards
- Favor clear, boring, maintainable code.
- Use existing frameworks, patterns, helper APIs, lint rules, and test styles.
- Prefer explicit names and simple control flow over clever abstractions.
- Validate inputs at system boundaries.
- Keep side effects localized and observable.
- Preserve public APIs and data contracts unless the task requires a breaking change.
- Add comments only for non-obvious intent, invariants, or edge cases.
- Keep generated files, build artifacts, and local machine paths out of source unless expected by the repo.

## Test Expectations
- Run the most relevant tests for the files or behavior changed.
- Add or update tests when adding behavior, fixing bugs, changing contracts, or touching risky paths.
- Prefer existing test commands and fixtures.
- If tests cannot be run, state the reason and the exact command that should be run later.
- Do not claim a test passed unless you ran it and saw it pass.

## Documentation Expectations
Update documentation when changes affect:

- Setup, build, run, deploy, or test commands.
- Public APIs, configuration, schemas, data formats, or environment variables.
- User-visible behavior, workflows, permissions, or limitations.
- Operational expectations, migrations, or compatibility notes.

Keep docs concise and consistent with nearby docs. If a PRD or task brief exists, do not silently contradict it; note any intentional deviation.

## Safety And Security
- Never commit secrets, credentials, tokens, private keys, personal data, or local-only config.
- Do not disable security checks, auth, validation, rate limits, or logging merely to make code work.
- Treat file paths, shell input, network input, deserialization, and user content as untrusted unless proven otherwise.
- Avoid dangerous commands and destructive filesystem operations unless explicitly requested and clearly scoped.
- Do not add real-world harmful instructions, exploit steps, credential harvesting, or actionable contraband/weapon/abuse guidance. For fictional or game systems, keep sensitive content abstract and non-actionable.

## Dependencies
- Prefer the standard library and dependencies already used by the repo.
- Add a new dependency only when it clearly reduces risk or complexity.
- Before adding one, check license, maintenance status, size, security posture, and compatibility.
- Update manifests, lockfiles, install docs, and tests together.
- Do not vendor third-party code unless the repo already does so or the user asks.

## Multi-Agent File Ownership And Merges
- Treat files you did not edit as owned by someone else unless the task requires touching them.
- Prefer narrow path ownership: each agent should work in the smallest set of files possible.
- Coordinate carefully around shared contracts, schemas, migrations, generated files, and global config.
- When editing a shared file, read the whole relevant section first and preserve neighboring changes.
- If two changes conflict, keep both intents where possible and document the resolution.
- Leave clear handoff notes for unfinished work, assumptions, and integration risks.

## Commit Summary Format
When asked for a commit message or handoff summary, use:

```text
<type>: <short imperative summary>

- Changed: <main files or systems touched>
- Tested: <commands run and results>
- Notes: <risks, migrations, follow-ups, or "none">
```

Suggested types: `feat`, `fix`, `test`, `docs`, `refactor`, `chore`, `build`, `ci`.

## Pre-Handoff Checklist
Before handing off:

- Re-read the user request and confirm the change satisfies it.
- Review the diff for unrelated edits, secrets, debug code, and accidental formatting churn.
- Run relevant tests, linters, type checks, or build commands when available.
- Update docs if behavior, setup, commands, schemas, or contracts changed.
- Note any tests not run and why.
- Summarize changes, files touched, verification, and remaining risks.
