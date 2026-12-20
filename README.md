# Bipin Paul’s Engineering Skills

Seven portable [Agent Skills](https://agentskills.io) for working through a
software change, from the first design question to a reviewed local diff.
Use one skill directly or follow the [feature workflow](#from-a-feature-idea-to-reviewed-code).
The workflow works with a task description or an issue link.

| Start with | When you want to |
| --- | --- |
| [engineering-guidelines](skills/engineering/engineering-guidelines/SKILL.md) | Discuss a change, choose checks and apply Karpathy’s principles. |
| [grill-with-docs-for-review](skills/engineering/grill-with-docs-for-review/SKILL.md) | Identify unresolved design choices and record agreed decisions. |
| [spec-to-existing-issue](skills/engineering/spec-to-existing-issue/SKILL.md) | Draft a specification or apply it to an issue. |
| [tickets-to-existing-spec](skills/engineering/tickets-to-existing-spec/SKILL.md) | Decide whether to split a specification into smaller stages. |
| [implement-for-local-review](skills/engineering/implement-for-local-review/SKILL.md) | Implement and verify an agreed change, then inspect it before committing. |
| [task-orchestration](skills/misc/task-orchestration/SKILL.md) | Coordinate tools and workers, check results and write for the reader. |
| [update-codex-skills](skills/misc/update-codex-skills/SKILL.md) | Refresh selected Codex skills or plugins and verify the installation. |

The first six skills work across compatible agents. The updater uses the
Codex CLI. Each skill follows the [Agent Skills specification](https://agentskills.io/specification).
Install the plugin for your host or copy complete skill folders.

## Install

The marketplace and plugin both use `bipinpaul-engineering-skills`.
After installation, try this in a new session.

```text
Use engineering-guidelines to discuss adding retries to an invoice export.
What would we need to check to prevent duplicate deliveries?
```

### Claude Code and Claude Desktop

```text
/plugin marketplace add iAmBipinPaul/engineering-skills
/plugin install bipinpaul-engineering-skills@bipinpaul-engineering-skills
```

### GitHub Copilot

In VS Code, add the repository to the marketplace list in `settings.json`,
then install the plugin from the plugin browser.

```jsonc
"chat.plugins.marketplaces": ["iAmBipinPaul/engineering-skills"]
```

In Copilot CLI, run these commands.

```text
/plugin marketplace add iAmBipinPaul/engineering-skills
/plugin install bipinpaul-engineering-skills
```

### OpenAI Codex

```sh
codex plugin marketplace add iAmBipinPaul/engineering-skills
codex plugin add bipinpaul-engineering-skills@bipinpaul-engineering-skills
```

### Cursor

Use **Add Skills Marketplace** with the
[repository URL](https://github.com/iAmBipinPaul/engineering-skills).
Enable `bipinpaul-engineering-skills` under **Settings → Skills**.

### Other Agent Skills hosts

With the Vercel `skills` CLI, choose the skills and agent at the prompts.

```sh
npx skills@latest add iAmBipinPaul/engineering-skills
```

For a manual install, clone the repository.

```sh
git clone https://github.com/iAmBipinPaul/engineering-skills.git
```

Copy the individual skill folders under `skills/engineering/` and `skills/misc/`
into your [agent’s skills directory](https://agentskills.io/clients).
Keep each `SKILL.md` with its `references/` folder if present. Include
`task-orchestration` and `engineering-guidelines` for software work.
See [Dependencies and wrappers](#dependencies-and-wrappers) for optional tools.

## Update installed skills

In Codex, ask `$bipinpaul-engineering-skills:update-codex-skills` to update
a named skill, plugin or marketplace. The updater checks installed files
and verifies that unselected plugins on the same marketplace stayed unchanged.
To refresh this plugin directly, run both commands.

```sh
codex plugin marketplace upgrade bipinpaul-engineering-skills
codex plugin add bipinpaul-engineering-skills@bipinpaul-engineering-skills
```

On other hosts, refresh the marketplace and update the plugin. In Claude
Code, start with `/plugin marketplace update bipinpaul-engineering-skills`.
For the Vercel CLI, repeat the `add` command. For manual installs, pull the
repository and copy the updated folders.

## How the workflow works

Start a discussion with `engineering-guidelines`, the wrapper around
the original Karpathy skill. It loads Karpathy and `task-orchestration` together.
The other workflow skills reuse that guidance and the decisions already made.
No global instruction change is needed when you use the wrapper. Install its
dependencies first; see [Dependencies and wrappers](#dependencies-and-wrappers).

The wrapper puts reliable behavior and human understanding first. Choose simple
names that tell a maintainer what each value means. Keep related steps together
so someone can trace what happens on success and on failure. Extract a method
when it makes a rule clearer or keeps important behavior consistent. Agents
follow the same structure. See the [readability guidance](skills/engineering/engineering-guidelines/SKILL.md#write-readable-code-and-check-its-style).

For C#, use the repository's cleanup procedure and its approval rules. A
successful run on the changed files completes that step. Where the repository
has no procedure, the default is the full `csharp-style run`. Inspect the diff
before verification. See the [C# style workflow](skills/engineering/engineering-guidelines/references/csharp-style.md).

For .NET work, the [.NET build and run workflow](skills/engineering/engineering-guidelines/references/dotnet-build-and-run.md)
prefers connected Rider build tools, then runs matching outputs without another
build where supported. Aspire keeps its existing lifecycle and uses `--no-build`
after a matching successful build. Repository approval rules still apply, and
CLI builds remain available when Rider cannot perform the required build.

### Which checks apply

The [engineering guidelines](skills/engineering/engineering-guidelines/SKILL.md#choose-checks-for-the-change)
select checks while planning and revisit them during implementation and
review. A change to button text can stay small. Changing who can see an
invoice calls for a [server-side access check](skills/engineering/engineering-guidelines/references/security-review.md)
and a test with another tenant. A delivery retry calls for a
[recovery check](skills/engineering/engineering-guidelines/references/production-readiness.md)
for a request that succeeded before its response was lost.

The optional [data, diagnostics and testing specialists](skills/engineering/engineering-guidelines/references/dotnet-quality.md)
come from the [dotnet/skills](https://github.com/dotnet/skills) marketplace.
With that marketplace configured in Codex, install the plugins you need.

```text
codex plugin add dotnet-data@dotnet-agent-skills
codex plugin add dotnet-diag@dotnet-agent-skills
codex plugin add dotnet-test@dotnet-agent-skills
```

For a performance change, ask for comparable measurements. For a test run,
check which tests actually executed on each required target. A filter that
matched zero tests needs investigation.

### When a skill is missing

The agent [checks relevant skills during planning](skills/misc/task-orchestration/SKILL.md#handle-missing-skills).
If a specialist would materially help, the agent verifies the plugin and
its source, then groups install and enable options into one question.
For example, a slow invoice query might call for installing `dotnet-data`
and enabling an already installed `dotnet-diag`. A label edit needs neither.

You can approve all, select individual plugins or skip them. The agent
uses only the permissions you give it, remembers your choice for the task
and keeps working where possible. If a required check cannot run, it
explains what remains blocked.

### From a feature idea to reviewed code

| Step | Skill or action | What happens | Review boundary |
| --- | --- | --- | --- |
| 1. Discuss and agree | `engineering-guidelines` | Discuss a GitHub issue or plain task using Karpathy. Inspect facts, compare options, and agree on the smallest complete outcome and checks. | Discussion stays discussion. No issue is required to start. |
| 2. Check a design choice when needed | `grill-with-docs-for-review` | The engineering skill brings it in when an unresolved choice changes behavior or how to verify it. You can also request a check directly. | Reuse earlier decisions and keep any local documentation within the scope of your request. |
| 3. Save the specification | `spec-to-existing-issue` | Write agreed decisions into the existing issue, or create one parent when explicitly requested and no matching issue exists. | Draft requests stay drafts. Verify the target and publishing authority before writing. |
| 4. Split only when useful | `tickets-to-existing-spec` | Assess whether complete child stages improve implementation and review. Keep a small task as one issue. | Approve the concrete breakdown before publishing children. |
| 5. Implement and review | `implement-for-local-review` | Implement the standalone issue or selected child stage, run relevant checks, review, and fix findings. | Changes stay unstaged and uncommitted for local review. Workers finish or stop before handoff. |
| 6. Revise, commit, or continue | Give an explicit instruction | Fix review feedback on the same stage; commit or continue only as requested. | Code approval alone does not request a commit or another stage. |

Use an existing agreed specification and stage plan when available; repeat
design or ticket planning only when they need to change. A small issue can go
directly from specification to implementation. A general task can use Karpathy
and orchestration without taking the GitHub workflow at all. Starting one phase
does not request every later phase; an explicit request can cover several phases.

Keep one feature branch across stages. If you want to continue before committing,
say to keep the stages uncommitted so their review boundaries can be tracked.
Handoffs include the original review baseline and a snapshot of the reviewed
changes so a later chat can distinguish them from subsequent edits. When you
ask to commit a stage, the agent checks its dependencies against Git history
and verifies the proposed commit contents. If a prerequisite is uncommitted,
the agent uses any existing authority to commit that approved work. Otherwise
it explains the dependency and asks for the missing instruction.
After the last stage, the agent also checks the combined feature against the
parent specification before handing it back. Stage checks alone do not establish
that the combined feature works. Pushes, PR creation, deployment, and issue
closure follow their own explicit instructions.

Start the design discussion with the Karpathy wrapper and your issue or task:

```text
Use engineering-guidelines to discuss <issue link or task description>.
Let's agree on the approach first.
```

During discussion or implementation, the agent checks the code, tests, and
recorded decisions first. If the answer is clear, it continues. If a retry
could send a second invoice and the intended behavior is still open, the agent
brings in `grill-with-docs-for-review` and asks how to handle that case. Once
the choice is settled, it returns to the work you requested.

You can also ask for a design check directly.

```text
Use grill-with-docs-for-review to check what we missed in our agreed approach.
```

The agent reuses earlier decisions. If the plan is complete, it gives you the
result without another round of questions. You can also ask it to start
grilling immediately.

Then choose the next useful step:

```text
Use spec-to-existing-issue to update <issue link> with our agreed specification.

Use spec-to-existing-issue to create a specification issue in <owner/repo>.
Check for an existing matching issue first.

Use tickets-to-existing-spec to assess whether <issue link> needs smaller stages.
If it does, propose them before publishing.

Use implement-for-local-review for <standalone issue link>.
Leave the result uncommitted for review.
```

When planning a feature, the agent checks relevant installed skills against
the project's code and tests. A ready specification and each approved child
ticket include a short [Implementation handoff](skills/engineering/engineering-guidelines/SKILL.md#implementation-handoff)
with the goal, starting points, applicable skills, checks and review instructions.
Each child links to its parent and any prerequisites.

In a fresh implementation session, you can paste just the issue URL. The
agent checks the checkout, current issue, comments and prerequisites before
editing. It reads the parent for a child stage. Asking to review or plan
from that same link keeps the work within your request.

If an unrelated defect turns up during implementation or review, an
[independent worker](skills/engineering/implement-for-local-review/references/independent-finding.md)
checks for an existing issue while the main agent continues. With permission,
the worker files a new finding when needed. The main session receives just
the verified issue number, title and link. If publication or isolation is
unavailable, you get a brief explanation and a private draft path when
possible. The fix stays separate until you request it.

Example follow-ups after reviewing a stage:

```text
Fix the empty-state behaviour in this stage and leave it uncommitted.

Commit this reviewed stage only. Do not start the next stage.

Commit this reviewed stage and continue with the next agreed stage.
Stop again for my local review.
```

### When Matt's other skills help

Start with [engineering-guidelines](skills/engineering/engineering-guidelines/SKILL.md).
Karpathy's four principles apply throughout the work. Make important
assumptions visible, choose the simplest complete solution, keep edits
focused, and verify the result the user asked for. For example, a one-use
helper can be worth keeping when its name explains a business rule.
The [guide to all 27 Matt Pocock skills](skills/engineering/engineering-guidelines/references/matt-pocock-skills.md)
explains when each helps. Matt reserves some commands for you to start by name.
When you describe the result in your own words, the agent can still do the
work using the plugin workflow and the tools available to it.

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

### How the agents divide the work

This starts during discussion and exploration. The `engineering-guidelines`
wrapper loads the orchestrator and original Karpathy guidance before substantive
work. Later skills reuse guidance already loaded or being loaded, so they do
not start a loading loop or duplicate the execution strategy and model-use report.

```text
engineering-guidelines: the Karpathy wrapper
  -> task-orchestration: tools, worker models, and reasoning
  -> karpathy-guidelines: original principles, when installed
  -> grill-with-docs-for-review: a design choice that needs checking
```

For example, one worker can read issue comments while another checks the relevant
code. The main agent combines the evidence and discusses open choices with you.
A simple lookup can stay local. The design review uses Matt's grilling guidance
for open choices and `domain-modeling` to record agreed terms or decisions
when local edits are in scope. In a discussion-only task, proposed wording
stays in the conversation.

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

Your selected main agent remains the coordinator. It can do useful work while
workers investigate or implement separate parts. Each worker receives its scope,
relevant decisions, file ownership, and completion checks. Shared-file edits
and dependent work stay in order.

The coordinator sizes batches to what can be reviewed and verified. Completed
work awaiting review takes priority over filling worker slots. Repeated
mechanical changes can use a validated refactoring tool or transformation;
small edits can stay direct.

Worker models and reasoning levels are chosen from the current runtime, using
task difficulty, uncertainty, consequences, capabilities, and cost. No model
names are fixed in these skills. Reassess them when the work changes; one skill
can contain both simple extraction and difficult decisions. Model capability and
reasoning effort are separate choices. Keep the selected main model unchanged
and report any limits on worker selection. If a check shows that a worker needs more
reasoning or a more capable model, the agent changes the approach and records
why. If evidence or access is missing, it reports that gap instead of guessing.

### What comes back to you

At completion or a review/blocked handoff, you receive the result, relevant
file or issue links, checks actually run, and any remaining limitations. You
also receive a model-use report. This is the report's shape, not a fixed model
assignment:

| Work / agent | Model | Reasoning effort | Settings evidence | Outcome |
| --- | --- | --- | --- | --- |
| Main agent: coordination, integration, and final checks | Runtime value or not exposed | Runtime value or not exposed | Confirmed fields or unavailable | Result and check status |
| Worker: source investigation | Runtime value or requested model | Runtime value or requested effort | Confirmed fields or requested only | Findings and gaps |
| Worker: implementation or review | Runtime value or requested model | Runtime value or requested effort | Confirmed fields or requested only | Changes or findings |

Only agents that actually ran appear as completed work. Failed or stopped
attempts and model/effort changes are included; requests that never started are
marked as not run. The report distinguishes runtime-confirmed settings from
requested or inherited settings that were not confirmed. It never guesses an
unavailable model or reasoning level. A task handled only by the main agent
uses one short line with the same information and states that no subagents ran.

## Using the skills

### Shared execution policy

- **[task-orchestration](skills/misc/task-orchestration/SKILL.md)** chooses useful
  delegation, worker models, and reasoning effort from the current runtime's
  actual capabilities. It contains no fixed model names or provider-specific
  settings. The selected main agent owns scope, integration, and verification.
  Small tasks can stay local. When model selection or subagents are unavailable,
  the current agent continues with supported settings.
  Its [writing guidance](skills/misc/task-orchestration/SKILL.md#write-for-the-reader)
  also applies to replies and reports. It puts the main point first and preserves
  your meaning, tone, and technical names when editing a message.
- **[engineering-guidelines](skills/engineering/engineering-guidelines/SKILL.md)**
  is the first step for discussing an issue or task. It wraps
  `karpathy-guidelines` with scoped changes, proportionate verification,
  and your review boundaries. It preserves required architecture and security
  checks. It includes concise local guidance for use when the upstream skill is
  unavailable and reports that fallback. Direct use also applies
  `task-orchestration`, reusing it when already active.

The policy chooses model capability and reasoning effort separately. It weighs
uncertainty, consequences, tools, context, and total execution cost. Failed
checks can justify a stronger worker or more reasoning; missing inputs and
permissions must be resolved directly. Workers return evidence and check
results, and the coordinator verifies the combined outcome.

All engineering workflows and direct use of `engineering-guidelines` load
`task-orchestration`. For software work, including discussion and exploration,
the orchestrator loads or reuses `engineering-guidelines`.
Every completion or review/blocked handoff
includes a short report showing the main agent and each worker, the work each
handled, its model, reasoning effort, and outcome. It also records model or
effort changes and why they happened. Requested settings are labelled as
unconfirmed unless the runtime confirms them; unavailable values are reported
as not exposed. A task without subagents uses one short line.

Keep this report outside client-facing artifacts and copy-paste blocks. Shared
rules are maintained in these two skills rather than copied into every workflow.

### Optional direct upstream use

Using `engineering-guidelines` works across projects where the required skills
are installed. Calling the original Karpathy skill alone does not load the
shared execution policy. If you prefer that direct route, include both in your
prompt or optionally add the following to an instruction file your agent loads:

```text
Use task-orchestration to choose execution strategy for my tasks. Keep the
selected main agent responsible for the result. Apply this policy also when I
invoke an upstream skill directly, including Matt Pocock's or Karpathy's skills.
Reuse shared guidance already loaded or being loaded for the task.
Delegate useful independent work and choose suitable tools, available worker
models, and supported reasoning settings from discussion and exploration through
completion. Keep small tasks
local when delegation adds no value. For software work, load
engineering-guidelines through the orchestrator. Resolve skills by name,
including the host's namespace where needed.
At the final handoff, report which model and reasoning effort handled each
part, including the main agent. Distinguish confirmed settings from requested
or unavailable settings.
```

This repository does not modify global agent settings or select a parent model.
User instructions and the host's permissions still apply.

The original Matt and Karpathy skills do not reference our orchestrator.
Use our wrappers, adopt the instruction above, or combine them in a task prompt:

```text
Apply task-orchestration alongside <upstream skill name> for this task.
```

This adds our execution policy while preserving the requested workflow and scope.
It does not edit upstream packages. Installing our plugin alone does not apply
this instruction to every direct upstream invocation.

### Check workflow changes

Use the [workflow scenarios](tests/workflow-scenarios.md) for behavior checks
after changing these instructions. They cover engineering handoffs, writing and
Codex updates. Run implementation cases in a temporary repository
and use supplied tracker responses for publication cases. Keep expected results
separate from the evaluator's inputs. Structural validation alone cannot
establish that an agent follows the intended boundaries.

For a runnable example, use the [.NET invoice scenario](tests/workflow-scenarios.md#invoice-list-across-the-api-database-and-ui).
Use the .NET 11 SDK. With a compatible newer SDK, make sure both the .NET 11
and ASP.NET Core 11 runtimes are installed.
The project uses ASP.NET Core TestServer, an isolated SQLite database and
Blazor HTML rendering. No running database or browser is needed.

```text
dotnet test tests/dotnet/InvoiceChecks.csproj
```

### Engineering workflows

- **[grill-with-docs-for-review](skills/engineering/grill-with-docs-for-review/SKILL.md)** —
  Check a design directly or during an engineering task using Matt Pocock's
  `grilling` and `domain-modeling` skills. Reuse settled answers and ask about choices that
  affect the work. A standalone design check ends with its findings and any
  agreed local docs ready for review. When another workflow called the check,
  it resumes the original task within the scope you gave it.

  ```text
  Use grill-with-docs-for-review to check our agreed approach for <issue or task>.
  ```

  Use discussion-only instructions when you want proposed text without file
  edits. The wrapper can run this check automatically. You can also start
  Matt's separate `grill-with-docs` workflow by name in your host.

- **[spec-to-existing-issue](skills/engineering/spec-to-existing-issue/SKILL.md)** —
  Turn agreed decisions into a specification and update the existing issue
  when requested. Preserve relevant content and avoid duplicate issues.
  The existing name is retained. It also supports explicitly requested creation
  of a parent issue when no matching issue exists, and drafts without a target.

  API and internal-feature scenarios follow a representative caller from inputs
  through useful results and relevant failures. When model-output quality is
  part of acceptance, the specification includes representative evaluation
  examples, supported judgments, and any material cost limits. These are
  conditional details within the existing specification, not extra phases.

  ```text
  Use spec-to-existing-issue to update <issue link> with our agreed decisions.
  ```

  The wrapper uses the project's issue template or its local spec format.
  Start Matt's `to-spec` by name when you want his native workflow.
  See [the feature workflow](#from-a-feature-idea-to-reviewed-code)
  for the design, specification, ticket, and implementation sequence.

- **[tickets-to-existing-spec](skills/engineering/tickets-to-existing-spec/SKILL.md)** —
  First assess whether the specification needs smaller stages. Keep a small
  task as one issue. When splitting helps, propose stages and wait for plan
  approval before publishing. Reuse matching
  child issues and record each stage's scope, acceptance criteria, tests, and
  dependencies. Replacing a standalone handoff on the parent with stage links
  requires explicit approval. Stop before implementation.

  For wide refactors, keep batches that cannot pass checks independently and
  their integration checks within one implementation and review stage. Explain
  that larger review boundary before publishing the plan.

  ```text
  Use tickets-to-existing-spec for <parent issue link>.
  Propose the stages for my approval before creating or updating child issues.
  ```

  Matt's separate `to-tickets` command is available when you start it by name.

- **[implement-for-local-review](skills/engineering/implement-for-local-review/SKILL.md)** —
  Implement one agreed standalone issue or child stage using relevant coding skills and useful parallel
  subagents. Verify it, then stop with an uncommitted diff for local human review.

  Code review checks that the stage and its tests still match the agreed
  behavior. For a domain change, trace one example through the project
  glossary, the relevant accepted architecture decision record (ADR), the code,
  and the test. For example,
  shifts from 8–10 and 14–16 span eight hours and account for four hours worked.
  Check that the user-facing label and the tested value describe the same measure.

  Use once the selected issue has an agreed specification. Grilling and child
  tickets are optional. For a child stage, the agent follows the parent link.
  Example prompt:

  ```text
  Use implement-for-local-review for child issue <link> under parent issue <link>.
  Implement only this stage and stop for my local review. Do not commit.
  ```

  The wrapper runs the local implementation and uses installed review and
  technology skills where relevant. You can start Matt's separate `implement`
  workflow by name. Commit, push, PR creation, and the next stage each
  require an explicit request.

  The implementation wrapper passes the selected child and parent specification
  directly to reviewers. Supplied issue context and repository conventions
  satisfy review setup; a missing upstream setup file alone does not require
  running its setup workflow. Repository-required setup still applies.
  After the last stage, it checks the combined feature
  within the agreed test scope. Routine local builds and targeted tests are part
  of implementation, subject to user restrictions and environment permissions.
  Missing required inputs trigger a specific
  question. Checks that remain failed or blocked are reported explicitly, with
  a request for the details or approval needed to continue; they are not marked
  as passed.

### Dependencies and wrappers

Install `task-orchestration` with every task-specific skill and with
`engineering-guidelines`. The orchestrator's software route also needs the
engineering wrapper. Either shared skill can be the entry point; each loads the
other only when it is neither loaded nor being loaded. The engineering wrapper
then applies the upstream Karpathy guidance. Both shared skills ship in this
plugin. For a manual install, include `grill-with-docs-for-review` alongside
the shared skills to use the automatic design check.

| Plugin skill | Related upstream skills | How the plugin skill works |
| --- | --- | --- |
| `engineering-guidelines` | `karpathy-guidelines` and [task-specific Matt skills](#when-matts-other-skills-help) when relevant | [Offer relevant missing skills](#when-a-skill-is-missing) and use local guidance where sufficient. |
| `grill-with-docs-for-review` | `grilling`, `domain-modeling`, and the separate `grill-with-docs` command | Check the open decision and record agreed terms or decisions when local edits are in scope. |
| `spec-to-existing-issue` | `to-spec` | Use the project's issue template or the local spec format. |
| `tickets-to-existing-spec` | `to-tickets` | Assess the split, propose stages, and publish the approved breakdown. |
| `implement-for-local-review` | `implement`, `code-review`, relevant technology skills | Implement the agreed stage and review its full local diff. |

Install [Matt Pocock's skills](https://github.com/mattpocock/skills) and the [Karpathy guidance](https://github.com/multica-ai/andrej-karpathy-skills)
separately for their full workflows. Matt's `grill-with-docs`, `to-spec`,
`to-tickets`, and `implement` are user-invoked commands. The plugin
wrappers cover these tasks directly and can bring in skills that allow
automatic use. Your host's skill picker shows the names to use.

## Layout

The five skills under `skills/engineering/` and two under `skills/misc/`
share the same source across hosts. Keep each skill’s supporting files in
its own `references/` directory. The [readability research](docs/research/human-first-code-skills.md)
explains the rationale behind the guidance.

| Host | Marketplace | Skill paths |
| --- | --- | --- |
| Claude Code, Claude Desktop and GitHub Copilot | [Claude marketplace](.claude-plugin/marketplace.json) | [Plugin manifest](.claude-plugin/plugin.json) |
| OpenAI Codex | [Codex marketplace](.agents/plugins/marketplace.json) | [Plugin manifest](.codex-plugin/plugin.json) |
| Cursor | [Cursor marketplace](.cursor-plugin/marketplace.json) | Defined in the marketplace entry |

Keep the skill paths and plugin versions in sync across hosts. Check discovery
in an isolated profile and run the [workflow checks](#check-workflow-changes)
when changing a skill.
