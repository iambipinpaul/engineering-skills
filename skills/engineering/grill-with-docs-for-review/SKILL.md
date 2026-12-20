---
name: grill-with-docs-for-review
description: Use Matt Pocock's grilling for a requested design review or when engineering-guidelines finds an open choice that affects behaviour, compatibility, or acceptance tests. Record agreed terms and design decisions when local docs are in scope.
---

# Grill with docs for review

Help the user settle design choices that matter to the task. Reuse earlier
discussion and record agreed terms or important design decisions when local
documentation is part of the work.

## Load the workflow and context

Use `engineering-guidelines` for design checks and `task-orchestration`
for execution. Reuse active guidance and settled decisions.
If either skill is unavailable, use the other’s guidance to report it.
If both are unavailable, name them once up front, explain their roles
and link [Bipin Paul’s plugin setup](https://github.com/iAmBipinPaul/engineering-skills#install)
for missing copies. Continue the review with the steps below where possible.

Read the plan, prior decisions, repository instructions, and existing domain
documents. A plain task description is enough to start. If the project uses
`CONTEXT-MAP.md` or `GLOSSARY-MAP.md`, follow its map to the glossary for
the area under discussion. If both maps exist, use the repository instructions
and the scope of each map to find the right glossary. If the maps disagree
for the same area and the project gives neither precedence, show the proposed
definition and ask only which file owns it before writing. Check the relevant
source and tests before asking about current behaviour. Separate current
behaviour, proposed changes and open decisions.

## Pick up the discussion

When `engineering-guidelines` brings a specific gap, start with that choice.
Carry forward the evidence, agreed scope, and answers already given. The same
applies when the user asks to check an agreed plan or to start grilling now.

For a bare issue or a new idea with no agreed direction, start with a normal
discussion. Explain the problem, the proposed outcome, and the main trade-off.
Recommend the simplest approach supported by the evidence. Once the direction
is agreed, check for remaining gaps. Treat an issue label, your own proposal,
and silence as insufficient evidence of agreement.

## Check the open decisions

For a gap check, use Matt Pocock's model-invocable `grilling` skill. Use
`domain-modeling` when the choice concerns domain language or an architecture
decision. If the user has already invoked Matt's `grill-with-docs` through
the host, reuse its active guidance. This wrapper can run the check
directly when the host reserves that command for the user.
Focus on the decisions that prompted the check. For a requested review of the
whole approach, look for omissions, contradictions, and realistic failure cases
across the agreed scope.

Load each permitted skill using the host's supported mechanism. If a design
question reveals missing expertise, apply **Handle missing skills** in
`task-orchestration`. Continue the review with repository guidance where
sufficient. Keep installation choices separate from product decisions.

Compare the agreed plan with the issue, relevant source, and known constraints. Use Matt's decision-tree approach for remaining gaps: resolve prerequisites before asking questions that depend on them. In each round, ask a manageable group of consequential independent questions, with a recommendation and the relevant trade-off. Continue other independent investigation while a worker gathers facts.

- Investigate facts using available code, tools, and authoritative documentation. Delegate independent research through `task-orchestration` when useful; a simple lookup can stay local.
- Ask the user for product choices and constraints that cannot be established from evidence. Recommendations remain proposals until accepted.
- Reuse confirmed answers, including earlier discussion. Reopen a settled choice only when new evidence changes its consequences, and explain that evidence.
- Use the checks selected by `engineering-guidelines` to probe unresolved
  behaviour. For example, after a timeout, establish whether the provider can
  confirm delivery before asking the user how to handle an unknown outcome.
  Keep unrelated future features outside the interview.
- Finish when the material gaps in the agreed scope are resolved or explicitly deferred with their impact. If the check finds no material gaps, report that result without inventing questions to fill a round.

Wait for answers before resolving dependent questions. If the user asks to stop or proceed with a partial plan, summarize the remaining gaps and their effect rather than presenting unresolved choices as agreed.

## Record agreed decisions as they become clear

When the user requests this workflow directly, record relevant agreed decisions
in local docs unless the user limits the work to discussion, review, or drafts
only. When another skill brings a design question, use the original task's
scope for file edits. If that scope is read-only, summarize the decision in the
reply. Follow repository edit rules and leave documentation edits unstaged and
uncommitted.

When agreed content needs recording in either phase, load `domain-modeling` and its relevant format references independently of grilling. Follow the repository's existing formats and locations. Missing upstream documentation guidance uses the fallback below and does not start the interview early.

- Add or refine the term in the glossary for that area. Use the agreed business
  name and a short definition. If two meanings are easy to confuse, give one
  example where they differ. Keep feature plans in the specification.
- Write an architecture decision record (ADR) when the team chose between
  real alternatives, the choice is costly to reverse, and a future maintainer
  would need the reason. Record the choice, the alternative that mattered,
  and why the team chose this approach. If a new decision replaces an accepted
  one, preserve the original reasoning and link the two using the project's
  convention for superseded decisions.
- Create files only when there is agreed content to record. Keep open questions in the conversation or an existing planning document, clearly marked as unresolved.
- When the user requested discussion only, show proposed document content without writing files. Do not repeatedly request permission for edits already authorized by the workflow.

If neither repository conventions nor upstream format references are available, use a root `CONTEXT.md` with short definitions for agreed domain terms. Put qualifying architecture decisions in `docs/adr/`, following existing numbering when present. Include the decision, its reason, and relevant trade-offs. These are fallback formats, not a reason to move or replace existing documents.

Read back changed documents and inspect the diff. Check that each accepted statement follows from an agreed answer, that terms and decisions agree across files, and that no unrelated content changed.

## Hand off the design

Return the decision, what it means for behaviour or tests, any remaining gaps,
and links to docs you edited. Ask for a decision only if the answer still
matters. Reuse agreement the user already gave.

For a standalone design review, finish with the findings and any local docs
ready for review. When another workflow called this check, return to its
already requested work as soon as the blocking choice is settled. If a choice
is still open, pause the work that depends on it and continue independent work.
Keep tracker updates, commits, and publishing within the user's original scope.
