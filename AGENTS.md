# Agent instructions

## Branch-first workflow

Before changing any file:

1. Check the current branch and working-tree status.
2. Create and switch to a new feature branch from the current base branch.
3. Confirm that the new branch is active before editing.

Keep changes off `main` and other shared or protected branches. Use a short,
descriptive, kebab-case branch name. If the environment provides a branch
creation tool, use it. Otherwise use the normal Git branch workflow.

## Change discipline

- Read the relevant files and nearby documentation before editing.
- Preserve existing user changes. Do not reset, discard, or overwrite them.
- Keep each change focused on the requested task.
- Follow the repository's existing structure and naming conventions.
- Update directly related documentation when behavior changes.
- Do not commit, push, merge, or open a pull request unless the user asks.

## Verification

Before handing work back:

- Run the smallest relevant checks for the files changed.
- Inspect the final diff for accidental changes.
- Report what changed and which checks passed or failed.
