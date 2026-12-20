# Commit the reviewed stage

Use this procedure only when the user explicitly asks to commit a stage.

1. Identify any earlier stages this change needs. Check that their commits
   are in the proposed commit's history. A passing test in a worktree with uncommitted
   earlier work cannot establish that. If a dependency is missing, identify
   the stage and use any existing permission to commit it first. Otherwise
   ask whether to commit the prerequisite first or include it as part of an
   explicitly approved set of commits.
2. Confirm the target branch. Compare the proposed changes with the original
   baseline and the reviewed snapshot. Preserve later user edits separately.
   If overlapping edits make the approved change ambiguous, resolve that
   before committing. If excluded work could affect the result, run the
   relevant approved checks on the proposed contents in an isolated checkout.
   Use a temporary index or isolated checkout as needed to preserve the
   user's original staged and unstaged work.
3. Make one focused commit for the approved stage and its tests on the intended
   branch. When a temporary index advances HEAD, align the real index with
   the new commit while retaining the user's staged changes. Check the actual
   commit, `git diff --cached`, `git diff` and untracked files against the saved
   changes. Verify that the next commit would preserve the stage and that
   unstaged edits remain unstaged.
4. Start the next stage only if requested. Keep child issues open until
   the final PR merges unless the user chooses a different tracking convention.
