---
name: engineering-guidelines
description: Use for software design, debugging, implementation, review, or choosing a supporting engineering skill. Apply Karpathy's principles and select Matt Pocock's workflow when it helps with the task.
---

# Engineering guidelines

Apply these principles from software discussion and exploration through implementation and review. Apply orchestration whether this wrapper is invoked directly or through another workflow. Load each relevant skill once when its invocation policy allows it. Pass the applicable rules to workers.

This is the entry point around the original `karpathy-guidelines` skill.
Use this wrapper to load both Karpathy and the execution policy without changing
the upstream skill or global agent instructions.

## Apply orchestration once

Before substantive work, apply `task-orchestration` for tool, model, reasoning, delegation, skill-loading, and final reporting choices.

Treat this wrapper as being loaded before following that reference. If `task-orchestration` is already active or being loaded for this task, reuse its current strategy and work record instead of invoking it again. The orchestrator follows the same rule for this wrapper, so either skill can be the entry point without a loading loop. Continue the current task within its existing scope and permissions; orchestration does not require delegation for small tasks.

Use **Handle missing skills** in `task-orchestration` for shared skills
and selected specialists. If orchestration itself cannot load, give one
early notice naming the affected skills, their roles and the fallback
or blocked step. For missing skills, name the provider and link
[this plugin’s setup](https://github.com/iAmBipinPaul/engineering-skills#install)
or the [external skill guide](https://github.com/iAmBipinPaul/engineering-skills#dependencies-and-wrappers).
For disabled plugins, give verified enable steps. Respect invocation
limits, report uncertain status honestly and make no automatic changes.

## Load the original guidance

Resolve `karpathy-guidelines` from `andrej-karpathy-skills` by name using
the host’s skill mechanism or permitted file access. Read it once and
apply the adaptations below. Leave upstream files unchanged.

If unavailable, include it in the same notice and use the self-contained
principles below. Never claim the upstream skill ran when it did not.

## Discuss an issue or task

A discussion can start from a GitHub issue, another tracker, or a plain task
description. An issue is not required to explore the problem. Read available
evidence, explain the current behaviour and options, and agree on the smallest
complete outcome and how to verify it.

Before asking each design question, even when resuming a discussion, check it
against earlier findings, agreed decisions and relevant project evidence.
Reuse verified findings and revisit only the code, tests or docs needed to
fill a gap or refresh stale evidence. Skip answered questions even if still
listed. Preserve established safeguards. If a stated requirement conflicts
with current behaviour, explain the difference. State what's settled and ask
only about unresolved trade-offs that affect the outcome.

For a non-code task, apply the same principles to its inputs and deliverable.
Use suitable evidence checks; do not introduce code, application tests, or issue
tracking just because this wrapper is loaded.

## When to bring in a design review

Start with the request, earlier decisions, repository docs, code, and tests.
When these settle the expected behaviour, continue with the requested work.
Use engineering judgment for implementation details that meet the same contract.
Use `grill-with-docs-for-review` when the user asks for a design check or when
you find a specific open design choice whose answer would change the behaviour,
compatibility, or acceptance tests. You can invoke it during planning,
implementation, or review without asking the user to start another workflow.

For example, if an import can fail after saving some rows, find out what the
project promises on retry. If the contract settles it, implement or review
against that contract. If two retry behaviours are plausible, bring that choice
to the review with the evidence, a recommendation, and a test that would
distinguish them.

Pass the current scope, settled decisions, remaining question, and permissions
to the review. Reuse it if already active. If the skill is unavailable,
include it in the notice and handle the same question here. Once the
decision is settled, resume the requested work. A request for discussion
or review keeps that scope.

## Choose a supporting skill

During software research and planning, read the target repository's instructions,
project files, affected code, and nearby tests. Check the available catalog and
read the relevant specialists before proposing a design or drafting a spec.
Use their guidance to identify existing patterns to reuse and checks that
exercise the acceptance criteria. Keep the applicable skill names and a short
reason for each with the work they support. Reassess that selection per stage.
When drafting without a checkout, flag unverified starting points and use the
available evidence. Leave unknown paths and tools open.

For example, an endpoint stage might use `dotnet-aspnetcore:dotnet-webapi` for
request validation. A Blazor stage might use `dotnet-blazor:author-component`
for rendering and `dotnet-blazor:fetch-and-send-data` for asynchronous loading.

Check the selected skills before the work they support. Include Matt
Pocock’s specialists, such as `grilling` for a design interview, only
when that work is needed. Apply the same rule to .NET checks and Aspire
lifecycle work. A repeated EF Core query merits a query specialist.
A Blazor label change alone needs neither EF Core nor Aspire.

Use the smallest workflow that answers the question in front of you. For a
hard-to-reproduce failure, use `diagnosing-bugs` to find a reliable check.
For a caller that must coordinate several steps to use one business rule, use
`codebase-design` to see whether a simpler interface would help.

Use `prototype` when someone needs to try a workflow or compare screens to
make a decision. Build the smallest disposable example within the requested
scope. For discussion-only work, describe what the example would show. Once
the user has tried it, carry the decision and a concrete acceptance check back
to the task. Use production code and its normal checks for the actual feature.

When the user asks which workflow fits, or a task needs another specialist,
consult [Matt Pocock's skills by task](references/matt-pocock-skills.md).
It covers research, issue triage, multi-session planning, full-spec
implementation, retrospectives, handoffs, and the wrappers in this plugin. Follow
the guide's distinction between skills you can select as needed and workflows
the user starts. Reuse any wrapper already handling the task. For routine
work, apply the four principles below and continue.

## Choose checks for the change

During planning, implementation and review, follow the paths the change
affects. Read only the relevant guidance. A wording change on a Blazor page
rarely needs a database or deployment review.

- For EF Core access, a .NET performance question or .NET test work, use
  [.NET data, performance and testing](references/dotnet-quality.md) to
  choose a specialist and the evidence needed.
- For .NET UI interactions, navigation, layout or browser-dependent bugs,
  use [dotnet-browser-testing](../dotnet-browser-testing/SKILL.md) to choose
  a check. Keep existing test requirements and permissions. Skip browser
  runs when the change needs no browser evidence.
- For permissions, ownership, tenant boundaries, user input or sensitive
  data, follow the [security review](references/security-review.md) through
  the server operation, including a denied case.
- For external calls, background work, durable writes or rollout compatibility,
  use [production readiness](references/production-readiness.md) to check
  failure, recovery and what remains after a partial operation.

Resolve questions from project rules, code and tests first. Carry only
material risks into the spec as observable outcomes. During implementation
and review, compare those outcomes with the actual result and remaining
state. Keep investigations, tools and external actions within the request.

## Implementation handoff

For a ready standalone specification or an approved child stage, put one
short `## Implementation handoff` near the top of the issue body. Use these
fields in both workflows. Link to details already in the issue.

- **Goal** — Name the observable result and scope. For a child, link the
  parent and any genuine prerequisites. Mark pending dependencies clearly.
- **Start** — Point to the relevant code, tests and repository instructions.
- **Skills** — Name the applicable skills and why each helps this task. Distinguish
  required capabilities from recommendations. Give a project fallback where
  possible. Keep local installation decisions out of the issue.
- **Verify and return** — Tie checks to the acceptance criteria. Leave the
  reviewed changes unstaged and uncommitted with results and any limitations.

Update the existing section in place on subsequent runs. Keep open decisions
visible. A planning parent with assigned children should direct readers to
those stages so a fresh session cannot mistake it for a single implementation.

## Apply the principles within the task

1. **Understand the required behaviour.** Inspect relevant code, tests, and repository rules. Distinguish facts, agreed decisions, and assumptions. Resolve technical facts from evidence. Ask when an unresolved choice changes behaviour, scope, or authority; keep independent work moving. Reuse settled decisions unless new evidence creates a material conflict.
2. **Build the smallest complete solution.** Reuse suitable existing code. Add abstractions, dependencies, and configuration only for a current need. Preserve required architecture, service lifetimes, validation, security, and data-integrity checks. Judge simplicity by clarity and required behaviour, not line counts or blanket bans on interfaces.
3. **Keep changes focused.** Tie every edit to the requested outcome or a necessary prerequisite. Match existing conventions and preserve unrelated user work. Remove code made unused by this change after checking callers. Report unrelated cleanup separately. A review-only or planning request does not authorize implementation.
4. **Verify observable outcomes.** Define success in terms of behaviour and evidence. Choose checks proportionate to the change and follow required repository gates. Add a regression test for a reproducible bug when it provides useful protection. Simple prose edits can use direct inspection. Broaden verification for integration risk or unresolved failures, rather than running everything by habit.

For design and specification work, apply these rules to scope, decisions, and acceptance criteria. Do not start coding or running application tests just because this skill is loaded.

For work with several steps, pair each important change with an observable
result. For example, an invalid import should leave the stored rows untouched.
That gives the implementation and its reviewer the same success criterion.

For a standalone review, pass the requested baseline, scope and issue or task
directly to reviewers. Use that specification even when commit messages
mention other issues. For work in progress, check the index and worktree
separately and include relevant untracked files. See the
[review guidance](references/matt-pocock-skills.md#plan-build-and-review).

For a confirmed, actionable finding outside the review scope, use only
`references/independent-finding.md` from `implement-for-local-review` when
available. Leave the reviewed files unchanged and respect any limits on
drafts or tracker writes. If the reference or isolation is unavailable,
report the limitation and leave investigation for a separate session.

When reviewing business behaviour, use the relevant glossary and accepted
architecture decisions to work out one example that distinguishes the rule
from a plausible mistake. Compare that result with what the code does, the
label the user sees, and the test's expected value. A passing test can encode
the same mistake. If a new requirement conflicts with an accepted decision,
surface the conflict before changing the rule.

## Write readable code and check its style

Write code that works reliably and that a human maintainer can understand and
change with confidence. Agent convenience comes second. Use familiar project
patterns. Make it easy to trace the inputs, decisions, state changes, and
results, including what happens when an operation fails. Break a dense
expression into named steps when that makes the logic easier to follow.

Give variables simple names that say what their values mean. Use the project's
domain terms and include units when the type leaves them unclear. For example,
`elapsedMinutes >= timeoutMinutes` tells the reader when a request has timed
out. Use verbs for actions and names like `isEligible` for true-or-false checks.
Keep published API names intact during a readability edit.

Keep related steps together when a reader needs to see them in order. Extract
a helper when it makes a rule easier to understand, keeps a correctness check
in one place, or makes a concrete maintenance task easier. One caller can be
enough. Combine forwarding helpers when following them obscures the operation.
Choose the boundary by what the reader needs to understand. Method length,
file count, and worker assignments are poor reasons on their own to split code.

Share a domain rule when its callers need the same behaviour. Similar-looking
code can serve different rules that change independently. Introduce a type or
interface when it protects a needed contract or makes responsibilities clearer.
Use a comment for a constraint or decision the code alone cannot explain.

Prefer `class` for new C# types. Give data carriers explicit, clearly named
properties. Choose a `record` when the design needs a record feature, such as
value equality for two date ranges with the same start and end.

Keep business logic out of data transfer objects (DTOs). Put a rule that
protects an object's state in the method that changes that state. For example,
if only draft invoices can be approved, `Invoice.Approve()` checks the status
before changing it. The application service loads and saves the invoice.
`InvoiceSummaryDto` carries the resulting status to the caller.

Follow repository rules for indentation, spacing, blank lines, braces, imports,
and naming. When formatting is authorized, follow the repository's cleanup
procedure on the task's files, then inspect the diff before final verification.
Review names, boundaries, and logic as part of reviewing the behaviour. Keep
readability improvements within the requested change.

For C# implementation or review, read [C# style workflow](references/csharp-style.md)
to select the repository's cleanup procedure or the default `csharp-style`
workflow. For a review-only request, inspect the code and existing results.
Other languages use their repository's tools.

For .NET builds, standalone execution, tests that build, or Aspire startup and
resource updates, read [.NET build and run](references/dotnet-build-and-run.md).
It covers the Rider build preference, reuse of current outputs, CLI fallback,
and coordination with the existing Aspire lifecycle.

## Preserve workflow boundaries

The invoking workflow controls its review checkpoint and publishing scope. Carry those rules into supporting skills and worker briefs. Reuse existing authorization for routine work necessary to finish the request; ask only for genuinely missing permission. Loading this skill grants no additional authority to commit, publish, deploy, or start another stage.

Report what changed or was decided, the evidence checked, and any unresolved limitation. Distinguish failed, blocked, and unrun checks from passes. A failed check calls for scoped investigation; it is not evidence that the requested work is complete.

## Source

This wrapper's adaptations are inspired by the four principles in [multica-ai/andrej-karpathy-skills](https://github.com/multica-ai/andrej-karpathy-skills), which derives its guidance from Andrej Karpathy's observations. It does not bundle or modify the upstream skill.
