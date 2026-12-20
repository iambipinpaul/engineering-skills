# Verify the combined feature

Review the finished feature against the parent specification and every child
stage's acceptance criteria. Use the original feature starting point and all
current feature changes, including uncommitted work. Exclude unrelated work.
Ask for the starting point if the available evidence cannot establish it.

Check that the stages work together. For example, check that a caller passes
the values the changed API expects. Rerun the agreed feature-level regression
and integration checks on the combined changes, following the repository's
verification and approval rules. Report the combined result separately from
the current stage's result.

Leave any fixes uncommitted for local review. Start unfinished stages, commit,
or publish a PR only when the user has explicitly requested that action.
