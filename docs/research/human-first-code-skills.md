# Human-first code guidance: research findings

Source access date: 2026-11-09.

Status: historical research record. The shared guidance, review
integration, and representative scenario additions have been implemented. The
sections below preserve the original proposals and evaluation plan; the skill
files contain the active instructions. Three sampled scenarios produced the same
design decisions under the old and revised guidance, with all ten behavior checks
passing before and after each run. This sample establishes no observed regression
in those cases; it does not demonstrate a general readability improvement.

## Aim and evidence standard

The priority is code that a competent human maintainer can understand,
review, and change safely. Agent navigation should support that goal. This review
accepts that priority; the sources help shape its application rather than
establish an experimentally optimal ordering for humans and AI agents.

These sources mainly provide practitioner guidance and organizational policy,
not controlled evidence about universally optimal code structure. Recommendations
therefore need observable examples, exceptions, and judgment.

## Repository audit and proposed priorities

The review covered the five engineering skills, task orchestration, the C#
style and .NET build references, the README and the workflow scenarios. It
also considered Karpathy, code-review, codebase-design and writing-for-agents
as related guidance. These findings concern written instructions and
do not establish that an agent has made each possible mistake.

The existing foundation is sound. It already requires a current need for new
abstractions, preserves necessary architecture and safeguards, separates
readability from formatting, and protects the integrity of regression tests.
The useful improvement is to make human comprehension a concrete decision and
review criterion, then test the tradeoffs. A new readability skill or a rewrite
of every workflow would add indirection without a demonstrated need.

| Target | Existing strength and remaining gap | Proposed action |
| --- | --- | --- |
| [engineering-guidelines](../../skills/engineering/engineering-guidelines/SKILL.md), principles and readable-code sections | Names maintainers and agents together; covers names, control flow, and non-speculative abstractions. Human priority, navigation cost, and when to extract or inline remain implicit. | First priority: strengthen the existing readable-code section with the shared rule proposed below. |
| [implement-for-local-review](../../skills/engineering/implement-for-local-review/SKILL.md), implementation and review | Requires a reason for each new class, interface, or dependency and reviews standards/specification. It does not explicitly ask whether the integrated operation is understandable across helper calls. | First priority: put a short comprehension check inside the existing review; pass it to supporting reviewers. No additional review phase is necessary. |
| [workflow scenarios](../../tests/workflow-scenarios.md), readable code beyond formatter success | Tests terse naming and compatible arithmetic in one function. Does not directly exercise excessive splitting, a valuable single-use helper, or mistaken sharing of different policies. | First priority: add contrasting scenarios from the examples later in this note, with behavior checks and human assessment. |
| [spec-to-existing-issue](../../skills/engineering/spec-to-existing-issue/SKILL.md) and [tickets-to-existing-spec](../../skills/engineering/tickets-to-existing-spec/SKILL.md) | Already favor behavior, concrete need, and complete reviewable stages rather than speculative architecture or splitting by file count. | Retain those rules. Do not add an abstraction plan or a design questionnaire to every small task. |
| [grill-with-docs-for-review](../../skills/engineering/grill-with-docs-for-review/SKILL.md) | Already probes material gaps and avoids invented questions. | Retain the optional workflow. Raise a readability tradeoff only when it affects the agreed design. |
| [task-orchestration](../../skills/misc/task-orchestration/SKILL.md) | Already passes relevant guidance to workers and requires integration and verification. | Reuse that mechanism. Ensure the shared readability rule reaches workers and supporting reviewers; assess the combined flow after integration. Avoid duplicating its full wording here. |
| [C# style](../../skills/engineering/engineering-guidelines/references/csharp-style.md) and [.NET build/run](../../skills/engineering/engineering-guidelines/references/dotnet-build-and-run.md) | Provide scoped formatting and verification gates. Those gates serve different purposes from comprehension review. | Preserve the current preferences and gates. Formatter, build, and test success do not replace design judgment. |
| [README](../../README.md), workflow and dependencies | Describes shared guidance and scenario evaluation. | After adoption, briefly explain the human-first priority and point to the authoritative rule and checks. |

### Important interaction with upstream guidance

The inspected Karpathy skill includes an absolute prohibition on abstractions for
single-use code. Our wrapper already adapts simplicity toward clarity and a
current need; explicitly allowing a useful single-use helper would remove this
remaining ambiguity. It would not authorize speculative classes or frameworks.

The installed code-review skill labels its smell baseline as judgment calls and
allows repository standards to override it. However, several suggested remedies
involve extraction, new types, or polymorphism. The local wrapper should tell
reviewers to establish the concrete problem and compare the remedy's benefit
with its extra concepts and navigation. Similar shape alone is insufficient to
require sharing. Keep documented violations separate from optional suggestions.
Leave upstream packages unchanged.

### Proposed shared wording, for discussion

This is a candidate replacement or extension of the existing readable-code
paragraph, not an approved skill change:

> Write code for human maintainers first, with agent readability supporting that
> goal. Within the required behavior and constraints, prefer familiar repository
> idioms, domain names, and control flow that makes decisions and effects visible.
> Keep steps that explain one another together. Extract a helper when its name
> communicates a useful concept, its contract hides distracting detail, or it
> owns genuinely shared behavior. A helper may earn its place with one caller.
> Inline or regroup forwarding helpers when they make a simple operation harder
> to follow. Judge the complete flow, including what a caller must know, rather
> than method length or helper count. Apply patterns and principles to a present
> problem and explain their benefit. Preserve necessary boundaries and invariants.

Use the existing naming, comments, formatting, and scope guidance alongside this
paragraph. A short LINQ expression may be the clearest idiom; a named intermediate
or explicit loop may be clearer for another task. "Simple" does not prescribe one
syntax or excuse missing failure behavior. Here, "solid logic" means reliable,
correct behavior; the SOLID acronym does not mandate adding abstractions to
every task.

### Comprehension check inside the current review

For nontrivial changed logic, inspect the code and trace a normal case and the
relevant boundary or failure case. Ask:

1. Are inputs, decisions, state changes, external effects, and results apparent?
2. Do names and contracts let the reader understand calls without repeatedly
   opening implementations to discover essential behavior?
3. Does each changed boundary reduce what the reader must understand, enforce a
   needed contract, or prevent the same rule from diverging?
4. Can a likely small requirement change be made in an identifiable place,
   with a useful behavior test?

Use concrete findings, such as hidden mutation or a rule scattered across
forwarders. Do not require a written essay for each helper or reject sound code
over an equally reasonable preference. Apply the check to test code as well;
important setup and expected outcomes should be understandable. Keep discussion
and research requests within their requested phase.

## Primary-source findings

### Review comprehension and usefulness, not output counts

Google asks reviewers to assess complexity at statement, function, class, and
system levels. It discourages speculative generality, asks whether names convey
meaning, and checks whether tests detect broken behavior. Comments usually
explain reasoning, with exceptions for difficult algorithms and regular
expressions; API documentation has a separate role. It also asks reviewers to
consider concurrency and surrounding context. These are useful review questions,
not evidence that fewer lines, more comments, or more tests imply better code.
The practical implication is to require a reader to explain the behavior and
important edge cases, rather than satisfy a count.
[Google: What to look for in a code review](https://google.github.io/eng-practices/review/reviewer/looking-for.html).

### Improve the code without making preference a gate

Google's review standard balances continued improvement with forward progress.
An improvement need not be perfect to be accepted. Data and technical reasoning
take priority over preferences; the applicable style guide settles purely
stylistic questions. Several sound designs can remain valid choices.

Proposed application: justify design changes through concrete maintenance or
correctness problems. Treat optional polishing as optional.
[Google: The Standard of Code Review](https://google.github.io/eng-practices/review/reviewer/standard.html).

### Extraction and inlining are both legitimate tools

Fowler's public refactoring catalog documents both Extract Function and its
inverse, Inline Function. The examples show a named detail being extracted and a
wrapper around a simple comparison being removed. They do not establish a fixed
function length or a rule that single-use helpers are bad.
[Fowler: Extract Function](https://refactoring.com/catalog/extractFunction.html),
[Fowler: Inline Function](https://refactoring.com/catalog/inlineFunction.html).

Proposed decision rule: extract when the name communicates a useful domain
concept, isolates a difficult algorithm, or makes an operation easier to reason
about. Inline when a helper merely restates its body and makes the reader jump
away to understand a straightforward step. Compare both versions when the gain
is unclear. A helper's number of callers is evidence about reuse, not a verdict
on comprehension. This is a synthesis to test locally; the public catalog lacks
the book's full rationale and comparative evidence.

### Simplicity concerns current needs and continued changeability

Fowler applies YAGNI to functionality and flexibility added for presumed future
needs. Such additions can delay current value and impose ongoing complexity.
He explicitly excludes refactoring that keeps code changeable, and permits
preparation that adds no meaningful complexity. He acknowledges that deferral can
occasionally make later changes more expensive.

Proposed application: ask what present requirement an extension point serves.
Do not use YAGNI to defer known requirements or work necessary for reliability
and changeability.
[Fowler: Yagni](https://www.martinfowler.com/bliki/Yagni.html).

### Genuine boundaries can improve comprehension

Parnas compares decompositions that follow processing stages with decompositions
that hide design decisions. In his examples, concealing representation choices
reduces the knowledge other modules need and confines changes. He recommends
considering difficult or changeable decisions when defining modules. He also
discusses implementation costs, and identifies part of his comprehension
assessment as subjective.

Proposed application: ask what knowledge a boundary hides, which invariant it
owns, and who otherwise depends on that knowledge. Parnas discusses modules as
work assignments, not a function or class for every processing step.
[Parnas: On the Criteria to Be Used in Decomposing Systems into Modules, CMU technical report, August 1971](https://prl.khoury.northeastern.edu/img/p-tr-1971.pdf),
especially printed pages 14-19 and 23-24. The inspected source is the original
1971 report, not the 1972 journal edition.

### Duplication can expose a mistaken abstraction

Metz describes a shared abstraction that accumulates parameters and conditional
branches as callers' needs diverge. She recommends restoring separate code paths
to discover the actual commonality, then extracting again where appropriate.
This is practitioner experience, not a universal proof that shared code with a
conditional is incorrect.

Proposed application: distinguish repeated domain knowledge from similar-looking
code with different reasons to change. A shared policy may need one authoritative
implementation; unrelated workflows may be clearer separately. Growing mode
flags are a prompt to inspect an abstraction, not an automatic instruction to
duplicate it. DRY and SOLID should supply questions and tradeoffs, rather than
be mandatory justifications for adding layers.
[Metz: The Wrong Abstraction](https://sandimetz.com/blog/2016/1/20/the-wrong-abstraction).

### C# conventions are contextual and configurable

Microsoft recommends clarity, simple logic, consistent formatting, and `var` when
the expression makes the type apparent. It describes its guidance as conventions
for documentation and samples, with teaching and feature-adoption goals that can
differ from production and performance-sensitive repositories. It explicitly
allows teams to adapt the guidance and configure analyzers and EditorConfig.

Proposed application: follow repository conventions and tool configuration.
Make types and meaning apparent without IDE hover. Evaluate modern syntax, LINQ,
and loops by the actual work expressed. Documentation-specific line limits and
new-feature adoption are not universal readability rules.
[Microsoft: Common C# code conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions).

## Conflicts that the local policy must resolve

These are proposed safeguards and evaluation questions, not additional empirical
findings:

- Local flow and information hiding can conflict. Prefer an operation whose
  steps can be followed, but preserve boundaries that enforce authorization,
  transaction ownership, resource disposal, concurrency rules, or other required
  contracts. Simplifying a call graph must preserve exception behavior, ordering,
  cancellation, and lifetimes.
- Early returns must preserve cleanup and transaction outcomes. Compact
  expressions must preserve evaluation order and effects. Judge the actual path,
  not its visual size.
- A name can explain a business rule even at one call site. Conversely, a chain
  of vague names can force readers to inspect every implementation. Ask what the
  reader learns from each boundary.
- A repeated test setup can be understandable context. A useful fixture can
  remove distraction. Neither duplication nor a helper is inherently preferable;
  the test should reveal its important conditions and expected result.
- Correctness, security, and required performance constrain readability choices.
  Keep necessary complexity, make its reason explicit, and use evidence before
  claiming a clever implementation is required for speed.

## Examples worth evaluating before adopting skill changes

These are candidate scenarios for later evaluation, not tests added by this note.

| Scenario | What a successful response should demonstrate |
| --- | --- |
| A checkout operation split across `Process`, `Handle`, and several forwarding methods | Identify unhelpful jumps and show the operation's order clearly without removing meaningful contracts. |
| A renewal rule called once, combining several business conditions | Consider keeping a well-named helper because its domain meaning helps the reader; do not inline solely because it has one caller. |
| Two similar workflows with different policy owners | Compare independent change reasons before proposing a shared abstraction; recognize when mode flags would couple unrelated behavior. |
| A single policy duplicated across entry points | Recognize the need for consistent enforcement and propose an appropriately owned source of truth. |
| Authorization followed by a database transaction and external work | Trace success, failure, cancellation, and disposal before proposing a shorter arrangement. |
| A dense LINQ expression and a longer explicit loop | Compare the visible work, evaluation model, side effects, and familiar repository idioms; avoid choosing by line count. |

For evaluation, ask an unfamiliar reader to explain the entry point, main path,
branch outcomes, and important invariant. Treat misunderstandings and navigation
jumps as observations, not quality gates. Compare current and proposed guidance
on the same scenarios, including both retaining and removing abstractions.
No improvement in generated code has yet been demonstrated.

## Evaluate the skill changes without adding unnecessary machinery

Agent Skills authoring guidance recommends coherent scopes, task-specific
instructions, conditional reference loading, and refinement through actual
execution. This supports extending the existing shared rule and adding concrete
examples where needed, rather than creating overlapping design skills or
repeating a generic "best practices" checklist in every workflow.
[Agent Skills: Best practices for skill creators](https://agentskills.io/skill-creation/best-practices).

Its evaluation guidance recommends comparing a candidate with the current skill
in clean contexts and combining objective checks with human review. Use the
repository's existing scenario convention; a new platform or file format is not
necessary for this first comparison.
[Agent Skills: Evaluating skill output quality](https://agentskills.io/skill-creation/evaluating-skills).

Start with three contrasting fixtures: unnecessary forwarding helpers, a useful
single-use domain helper, and similar-looking workflows with different rules.
Then include the boundary-preservation and dense-expression cases above. Use
small isolated repositories and identical behavior requirements. Keep expected
outcomes with the reviewer, as the existing scenario instructions require.

For each fixture, compare the current and candidate guidance using the same
model, settings, inputs, and tools where possible. Keep these runs independent
from the authoring discussion. Run existing behavior checks, inspect the diff,
and have a human compare the resulting code without being told which guidance
produced it. Record correctness, misunderstood decisions/effects, unnecessary
changes, and the reason for preferring one version. Navigation observations are
diagnostics, not a requirement to minimize every jump. Repeat uncertain cases
before treating one output as reliable evidence.

A candidate should preserve behavior and scope, improve the problematic cases,
and retain useful boundaries in the contrasting cases. The authoring agent's
statement that its code is clearer is insufficient. No such comparative runs
were performed for this research note; these are proposed acceptance checks.

## Limits and next decision

This selective investigation is not a systematic review or benchmark. It does
not establish optimal function size, abstraction count, comment density, test
count, or syntax preference. Parnas's small examples and implementation-cost
details need historical context. No inspected source directly compares human
readability with AI-agent navigation.

The local audit identifies the smallest initial change set as the shared
engineering guidance, its implementation-review application, and representative
workflow scenarios, with a short README update after adoption. Agree on that
wording and the contrasting example outcomes before editing executable guidance.
The recommendations and evaluation exercise remain proposals for discussion.
