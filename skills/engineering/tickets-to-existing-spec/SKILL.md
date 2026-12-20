---
name: tickets-to-existing-spec
description: Assess whether an existing issue needs smaller stages. Propose reviewable child issues with acceptance criteria, tests, and dependencies. Publish the approved breakdown and reuse matching issues.
---

# Tickets to existing spec

Plan stages from the parent specification. Follow the approval and publishing
rules below, the repository's instructions, and the user's scope.

Apply `task-orchestration` for execution and `engineering-guidelines` for
scope, simplicity and verification. Stay in planning mode.
If either skill is unavailable, use the other’s guidance to report it.
If both are unavailable, name them once up front, explain their roles
and link [Bipin Paul’s plugin setup](https://github.com/iAmBipinPaul/engineering-skills#install)
for missing copies. Use the parent specification and the planning steps below.

## 1. Read the specification and existing work

Resolve the existing parent issue from the user's link or an unambiguous conversation reference. Verify the repository and issue identity. Ask for the link if the target is unclear. Read the full specification, relevant comments, linked child issues, and applicable repository rules for issues, domain decisions, and testing. An inaccessible parent is a blocker, not a reason to create a replacement.

Inspect existing linked children and search the relevant tracker for other issues covering the same parent and scope, including closed issues. Match by behaviour and acceptance criteria, not title alone. Record which stages can reuse an issue, need an approved update, or need a new issue. Preserve completed work and checked acceptance criteria; ask about unclear overlap rather than creating a duplicate or reopening an issue.

## 2. Decide whether splitting helps

Keep one issue when its agreed scope fits one focused implementation and review.
Recommend child issues when several complete behaviours, meaningful dependency
boundaries, or review size justify separate stages. Explain the benefit in terms
of the actual work; neither file count nor the existence of a specification
requires a split. If splitting adds no value, return the existing issue as the
single work item and recommend direct implementation. Do not create a child
that merely repeats the parent or start implementation without a request.

## 3. Propose reviewable stages

If the user has invoked Matt Pocock's `to-tickets` through the host, reuse its
stage-design guidance with this wrapper's review and publishing rules. When
the host reserves that command for the user, use the stage fields and checks
below to prepare the plan.

Split the agreed scope into small, complete behaviours. Each stage should be
verifiable on its own and suitable for one local review and one later focused
commit. Include every layer the behaviour actually needs, rather than making
separate database, API, and UI tickets.

For a wide refactor, use the community skill's expand-and-contract approach:
add the new form, move callers in working batches, then remove the old form.
If some batches cannot pass the required checks independently, keep those
batches and their integration checks inside one implementation and review stage.
Describe the batches as steps within that stage, not separate child issues that
leave required checks failing. Explain this larger review boundary before plan
approval. This replaces the upstream exception that promises passing checks
only in a later integration ticket.

For each proposed stage, include:

- A short title, stage order, and parent specification reference.
- The user-visible result, scope, and relevant exclusions.
- Testable acceptance criteria tied to the parent requirements.
- Regression or acceptance tests and useful manual checks within the agreed
  test boundaries. Cover risks in the stage that introduces them. Keep an
  access check with the endpoint even when a later UI stage controls
  visibility. Identify where to verify behaviour that spans stages.
- Genuine prerequisites, using existing issue links or temporary stage identifiers until issues exist.
- The **Implementation handoff** from `engineering-guidelines`. Use the stage's
  code and tests to select skills and explain each choice. Include the parent
  and this stage's dependencies. Show any proposed handoff update for a reused
  child in the plan.
- Whether to reuse, update, or create the child issue, with the proposed changes to an existing issue.

If the parent has a standalone handoff, propose replacing just that section
with links to the planned stages. Make this edit explicit in the approval
request. Keep the parent specification intact.

Check that every in-scope parent requirement is covered, with no duplicated work or circular dependencies. Keep the parent specification as the source of truth. If planning reveals a material requirements gap, return that decision to the user rather than changing the specification here.

Keep stage work traceable to parent acceptance criteria or a necessary prerequisite. Identify existing modules to reuse before proposing new ones; leave detailed implementation choices open where the specification allows them. Keep unrelated cleanup and future enhancements outside the breakdown. Reuse settled decisions and test boundaries instead of asking for them again.

Present the breakdown and ask for approval before any tracker writes. Ask whether the stage sizes and dependencies are right, then revise as needed. Approval must apply to this concrete plan, including the proposed issue changes. If the user requested only a draft, approval of its content is not permission to publish; ask before writing. Reuse clear approval already given for an unchanged plan.

## 4. Publish only the approved plan

Re-read affected issues, including relevant comments, and check for newly
created matching children before writing. Reconcile concurrent changes and
ask if they materially conflict with the approved plan.

Reuse matching issues. Update only approved sections, preserving relevant
context, links, progress and unrelated metadata. Create only missing approved
children in dependency order. Replace temporary identifiers with real links
and use native parent-child and blocking relationships when supported.
Limit parent changes to those relationships and any explicitly approved
handoff update. Verify its stage links and preserve the specification, title
and state.

Follow repository triage rules instead of blindly applying the community skill's `ready-for-agent` label. Keep blocked work visibly blocked. Do not create labels, delete issues, or close/reopen issues as part of this workflow. Repeated runs must reuse the published stages rather than append duplicate sections or tickets.

Read back each affected issue. Verify its acceptance criteria, tests, parent
link and dependencies. Check that each approved handoff appears once near
the top, names the correct stage and uses real links even when the tracker
also stores native relationships. After an uncertain write, inspect the tracker
before retrying. Report partial results with saved links and remaining work.
Resume with the missing work only. If the tracker is unavailable, report
the blocker and keep unpublished drafts distinct from saved tickets.

If a create result cannot be established, stop further creates until it is
resolved. An unavailable read or a potentially stale empty search does not prove
that creation failed. Report the uncertainty and saved issue links rather than
retrying a create that may already have succeeded.

## 5. Stop at the planning handoff

Return the ordered stage list with issue links, dependencies, and what was created, updated, or reused. Distinguish saved tickets from unpublished drafts. If required details or publication verification remain missing, state the specific gap and explicitly ask for the issue reference, decision, or access setup needed to continue. Do not ask for secrets in chat or treat unverified publication as complete.

Hand off to `implement-for-local-review` for the selected issue only when the
user requests implementation. Replace the community skill's automatic next-ticket
step with this boundary. Reuse an explicit request that already covers the next
phase; ticket readiness or approval to publish tickets alone is not implementation
or Git publishing authority.
