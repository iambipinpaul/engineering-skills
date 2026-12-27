# From a feature idea to reviewed code

Use the [eight skills](../README.md#choose-a-skill) individually or combine
them in one request. Start with a task description or an issue link. If you
already have an agreed spec, [start with implementation](#implement-one-issue-or-stage).

[Discuss](#discuss-the-change) · [Write a spec](#write-the-specification) ·
[Split the work](#split-only-when-it-helps) · [Implement](#implement-one-issue-or-stage) ·
[Review](#review-the-local-diff) ·
[Checks](#which-checks-apply) · [Delegation](#how-the-agents-divide-the-work)

## Discuss the change

```text
Use engineering-guidelines to discuss <issue link or task description>.
Let's agree on the approach first.
```

[engineering-guidelines](../skills/engineering/engineering-guidelines/SKILL.md)
checks the project’s code, tests and decisions. It applies Karpathy’s
principles to surface assumptions, choose the simplest complete solution,
keep edits focused and verify the outcome. The [local principles](../skills/engineering/engineering-guidelines/SKILL.md#apply-the-principles-within-the-task)
cover the basics if the upstream skill is unavailable.

### Optional design check

In the [invoice example](../README.md#try-it), a timeout leaves a question
open. Did the receiver already accept the invoice? If the project’s
contract defines how to find out, the agent uses it. If two plausible
answers would change the behavior or tests, it brings in
[grill-with-docs-for-review](../skills/engineering/grill-with-docs-for-review/SKILL.md)
to help settle the decision.

You can also ask for this directly.

```text
Use grill-with-docs-for-review to check our retry plan for gaps.
Discussion only. Leave the files alone.
```

The agent reuses settled decisions. When local edits are in scope, it can
record agreed terms in a glossary or a lasting design choice in an
architecture decision record. A discussion stays in chat. A check called
by another workflow returns to the original request.

## Write the specification

[spec-to-existing-issue](../skills/engineering/spec-to-existing-issue/SKILL.md)
uses the project’s template when available. Choose one of these requests.

```text
Use spec-to-existing-issue to draft the retry spec here. Do not publish.
```

```text
Use spec-to-existing-issue to update <issue link> with our agreed spec.
```

```text
Use spec-to-existing-issue to create a parent issue in <owner/repo>.
Check for an existing matching issue first.
```

The agent preserves relevant issue content. For an API, the spec follows
a caller through the expected result and meaningful failures. If acceptance
depends on model output, include example inputs, how to judge the results
and any material cost limits.

A ready standalone issue or approved child stage includes an
[implementation handoff](../skills/engineering/engineering-guidelines/SKILL.md#implementation-handoff)
with the goal, starting points, applicable skills, checks and review
instructions. Each child links to its parent and any prerequisites.

## Split only when it helps

```text
Use tickets-to-existing-spec to assess whether <issue link> needs stages.
Propose the breakdown before publishing anything.
```

[tickets-to-existing-spec](../skills/engineering/tickets-to-existing-spec/SKILL.md)
keeps a small change in one issue. For larger changes, each stage should
deliver a behavior that you can verify and review independently. Keep
refactoring batches together if they need a shared integration check to pass.

Approve the plan before the agent creates or updates child issues. It reuses
matching children and records scope, acceptance criteria, tests and dependencies.
Replacing the parent’s standalone handoff with stage links needs your
approval too. Planning ends here unless you also requested implementation.

## Implement one issue or stage

```text
Use implement-for-local-review for <issue link>.
Implement just this issue and stop for my local review.
```

In a fresh implementation session, the issue URL alone can be enough.
[implement-for-local-review](../skills/engineering/implement-for-local-review/SKILL.md)
checks the checkout, issue, comments, prerequisites and any parent spec before
editing. A link supplied for planning or review keeps that scope.

The agent runs relevant local builds and targeted tests within your project’s
rules and permissions. Reviewers receive the agreed spec and project
conventions. A missing upstream setup file alone does not require a separate
setup workflow. After the last stage, the agent
[checks the combined feature](../skills/engineering/implement-for-local-review/references/verify-combined-feature.md)
against the parent specification.

## Review the local diff

**Changes stay unstaged and uncommitted.** Check the diff, test results and
any remaining limitations. Choose what happens next.

```text
Fix the retry test in this stage and leave it uncommitted.
```

```text
Commit this reviewed stage only. Do not start the next stage.
```

```text
Commit this reviewed stage and continue with the next agreed stage.
Stop again for my local review.
```

Keep one feature branch across stages. You can ask to keep several stages
uncommitted. The agent records each stage’s starting point and reviewed
changes so you can distinguish them later. Before a
[stage commit](../skills/engineering/implement-for-local-review/references/commit-reviewed-stage.md),
it checks the proposed contents and any prerequisites. If an earlier stage
needs a commit and permission is missing, it asks.

Approving code alone leaves it local. Committing, pushing, opening a pull
request, deploying, closing issues and moving to the next stage each need
a request that covers that action.

If an unrelated defect turns up during implementation or review, an
[independent worker](../skills/engineering/implement-for-local-review/references/independent-finding.md)
checks for an existing issue while the main agent continues. With permission,
the worker files a new finding when needed. The main session receives just
the verified issue number, title and link. If publication or isolation is
unavailable, you get a brief explanation and a private draft path when
possible. The fix stays separate until you request it.

## Which checks apply

The [engineering guidelines](../skills/engineering/engineering-guidelines/SKILL.md#choose-checks-for-the-change)
select checks while planning and revisit them during implementation and
review. A change to button text can stay small. Changing who can see an
invoice calls for a [server-side access check](../skills/engineering/engineering-guidelines/references/security-review.md)
and a test with another tenant. A delivery retry calls for a
[recovery check](../skills/engineering/engineering-guidelines/references/production-readiness.md)
for a request that succeeded before its response was lost.

See the [data, diagnostics and testing guide](../skills/engineering/engineering-guidelines/references/dotnet-quality.md)
for specialist selection and the [installation table](dependencies.md#technology-specific-recommendations)
for the corresponding plugins.

For a performance change, ask for comparable measurements. For a test run,
check which tests actually executed on each required target. A filter that
matched zero tests needs investigation.

For domain rules, compare the glossary, accepted decisions, code, label and
test against one example. Shifts from 8–10 and 14–16 span eight hours but
account for four hours worked. Which number should the screen display?

Choose names and a structure that let a maintainer trace success and
failure. A helper used once can be worth keeping when its name explains
a business rule. See the [readability guidance](../skills/engineering/engineering-guidelines/SKILL.md#write-readable-code-and-check-its-style).

For C#, use the repository's cleanup procedure and its approval rules. A
successful run on the changed files completes that step. Where the repository
has no procedure, the default is the full `csharp-style run`. Inspect the diff
before verification. See the [C# style workflow](../skills/engineering/engineering-guidelines/references/csharp-style.md).

For .NET work, the [.NET build and run workflow](../skills/engineering/engineering-guidelines/references/dotnet-build-and-run.md)
prefers connected Rider build tools, then runs matching outputs without another
build where supported. Aspire keeps its existing lifecycle and uses `--no-build`
after a matching successful build. Repository approval rules still apply, and
CLI builds remain available when Rider cannot perform the required build.

### Browser checks for .NET

Try [dotnet-browser-testing](../skills/engineering/dotnet-browser-testing/SKILL.md)
with the [isolated Blazor example](../skills/engineering/dotnet-browser-testing/references/setup.md).
For your own app, first confirm the managed engine can drive the relevant
controls and observe the expected changes. Then you can opt in with a short
entry in your project’s `AGENTS.md`.

```text
For interactive .NET UI changes, use dotnet-browser-testing within our
existing permissions. Keep all required tests. Share the actions, observed
results and sanitized screenshots. I’ll run the app locally for visual review.
```

Use a native browser when you request it, your project requires it or a
check depends on unsupported behavior or rendering fidelity.

## When Matt's other skills help

The [guide to Matt Pocock’s skills](../skills/engineering/engineering-guidelines/references/matt-pocock-skills.md)
explains when each skill helps and which commands you start yourself.
See [setup and wrapper differences](dependencies.md#core-recommendations).

| Situation | Skill and outcome |
| --- | --- |
| You need to try a workflow or compare two screens to choose a design. | Use `prototype` for a small disposable demo when the task allows it. Capture the choice and a concrete acceptance check in the existing spec or review notes. |
| Callers have to repeat a fragile sequence, or one business rule is scattered across several methods. | Use `codebase-design` to improve the affected interface and check it from a caller's point of view. |
| Several decisions depend on one another and discovery will take more than one session. | Request `wayfinder` to map the questions and their dependencies. Capture the decisions with `spec-to-existing-issue`. Use `tickets-to-existing-spec` if the agreed spec needs stages. |
| The same subsystem keeps causing trouble and you want a broader architecture review. | Request `improve-codebase-architecture` for a ranked set of opportunities to discuss. |
| A session took repeated corrections or the same mistake keeps returning. | Request `retro` to inspect the evidence and suggest improvements. When you choose a change, replay the case that exposed the problem. |

For a discussion-only request, proposals stay in the conversation. Creating
tracker issues, publishing a prototype, and pushing branches require a request
that covers those actions.

## How the agents divide the work

The engineering skills use [task-orchestration](../skills/misc/task-orchestration/SKILL.md)
for tools, workers, verification and [writing](../skills/misc/task-orchestration/SKILL.md#write-for-the-reader).
For software tasks it also loads `engineering-guidelines`. Both reuse active
guidance, so either can be your starting point. Small tasks can stay with
the main agent.

```mermaid
flowchart TD
    Request[Your request] --> Main[Main agent defines scope and checks]
    Main --> Tools[Choose tools and relevant guidance]
    Tools --> Choice{Would delegation help?}
    Choice -->|No| Local[Main agent does the work]
    Choice -->|Yes| Select[Choose available models and reasoning per task]
    Select --> Workers[Workers handle independent tasks]
    Workers --> Verify[Main agent integrates and verifies]
    Local --> Verify
    Verify --> Handoff[Result, checks, and model-use report]
```

For example, one worker can check issue comments while another reads
the code. Your main agent sets scope and file ownership, keeps dependent
changes in order and verifies results before the handoff. It limits parallel
work to what it can review. A validated refactoring tool can help with
repeated mechanical edits.

The agent chooses a worker’s model and reasoning effort separately, based
on the available tools, cost, uncertainty and consequences. It keeps your
main model. If worker selection is unavailable, it uses the host’s supported
settings. Missing evidence or access needs a specific follow-up.

### What comes back to you

You receive the result, links, checks that ran and any failed, blocked
or unverified work. The [model-use report](../skills/misc/task-orchestration/SKILL.md#report-model-use-at-handoff)
lists each agent’s work, outcome, model and reasoning effort. It distinguishes
confirmed settings from requested, inherited or unknown ones and explains
changes or stopped attempts. A solo task uses one line. The report stays
outside client-facing text.

### Optional direct upstream use

Karpathy’s and Matt’s original skills do not load this plugin’s shared
policy automatically. To use both, include this in your request.

```text
Apply task-orchestration alongside <upstream skill name> for this task.
```

For repeated use, you can put the same preference in an instruction file
your agent already reads. The plugin itself leaves global settings and
upstream packages unchanged.

[Back to the README](../README.md)
