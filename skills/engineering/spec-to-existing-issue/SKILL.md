---
name: spec-to-existing-issue
description: Turn agreed decisions into an issue specification. Draft it, update the existing issue, or create a parent when requested.
---

# Spec to existing issue

Write the specification from the agreed behaviour and test boundaries. Follow
the publishing rules below, the repository's instructions, and the user's scope.

The existing skill name remains available for compatibility. Existing issues
remain the default target; the new-issue path requires a request to create one.

Apply `task-orchestration` for execution and `engineering-guidelines` for
scope, simplicity and verification. Stay in planning mode.
If either skill is unavailable, use the other’s guidance to report it.
If both are unavailable, name them once up front, explain their roles
and link [Bipin Paul’s plugin setup](https://github.com/iAmBipinPaul/engineering-skills#install)
for missing copies. Use the project template and the planning steps below.

## Establish the target and source

Resolve the target from the request and conversation:

- **Existing issue:** verify the repository and issue identity. Read and update
  that issue. If a referenced issue is inaccessible, report the access gap;
  never create a replacement to work around it.
- **New parent issue:** only when the user requests creation and no existing
  target was selected. Verify the repository and search open and closed issues
  for the same agreed scope. Reuse an unambiguous matching open issue under the
  publishing rules below; ask about unclear matches or completed work. Create
  one parent only when no matching issue exists.
- **Draft or unclear target:** prepare the specification from available
  decisions. A draft does not require an issue link. Before publishing, resolve
  any missing repository or target and whether creation or updating is wanted.

Read the target issue and relevant comments when it exists, linked decisions,
and applicable repository instructions for issues and domain documentation. Use
the agreed conversation and current code as inputs. A completed grilling step
is optional, not a prerequisite. Distinguish confirmed decisions from suggestions.
Resolve material conflicts with the user rather than inventing agreement.

Reuse settled business decisions and test boundaries unless new evidence creates a material conflict; explain that evidence before reopening a question. Investigate technical facts in the code first. Specify the agreed behaviour and compatibility requirements without adding speculative features or prescribing new services, abstractions, or refactors without a concrete need.

If the user has invoked Matt Pocock's `to-spec` through the host, reuse its
specification guidance with this wrapper's publishing rules. When the host
reserves that command for the user, proceed with the steps below. Prefer an
existing public interface where a test can observe the agreed behaviour. Reuse
agreed test boundaries and discuss an open choice if it changes acceptance.

## Write a complete specification

Use the existing issue structure or repository template when present. Otherwise
cover the problem, agreed solution, relevant user scenarios, implementation
decisions, testable acceptance criteria, testing decisions, exclusions, and open
questions. Use only sections the task needs; do not pad a small task with invented
stories. Keep material unresolved choices visible. The specification is ready
only when the required behaviour and verification boundaries are settled.

Use the specialist selection from `engineering-guidelines` in the design
and testing decisions. For a ready implementation issue, include that skill's
**Implementation handoff** format in the specification, with each applicable
skill and its purpose. Keep draft handoffs in the draft. If a decision reopens,
flag the blocker in any existing handoff within the authorized update.

For each material risk identified during planning, give a concrete case and
expected result in the existing criteria. Include any state or side effect
that must stay unchanged. For a performance goal, record the workload, measure
and agreed target or baseline. Leave an unknown threshold open.

For API and internal features, use a representative caller journey where it
clarifies the relevant scenarios: where valid inputs come from, how the caller
invokes the feature, relevant failure paths, and how the result is used. Reuse
known scenarios and decisions; capture the journey within the specification
without adding a separate document or repeating an already settled interview.

When model-output quality is part of acceptance, agree representative examples,
judgments supported by domain expertise, and an assessment method. Include
important failure cases and mark uncertain labels explicitly; assess historical
user decisions rather than treating them as automatic ground truth. Record any
material evaluation-cost limits in the testing decisions. Specify rechecking
affected examples when context, tools, prompts, or models change. Scale the
evaluation to the feature and reuse suitable existing checks and tools.

## Apply the publishing override

- Interpret `to-spec`'s publish step as **write the specification into the selected issue body**. Update the existing issue by default. Use the authorized new-parent path only when no target exists. Do not put the only specification in a comment.
- Preserve relevant context, evidence, attachments, links, existing child-issue references, and tracking checklists. Revise existing specification sections in place. Where a confirmed decision replaces an old requirement, make the current rule clear and briefly identify the replaced decision when useful; do not leave contradictory requirements active.
- Use the community specification sections within the existing issue structure. Include clear, testable acceptance criteria derived from confirmed decisions. Keep unresolved questions explicit and do not present the specification as ready for implementation until material questions and test boundaries are settled.
- Preserve the title, assignees, milestone, project membership, issue state, and unrelated labels. Follow the repository's triage rules for any readiness label; replace `to-spec`'s automatic `ready-for-agent` step with the repository's actual readiness conditions. Do not create a new label or reopen a closed issue without direction.
- Repeated use updates the same issue and sections instead of appending another full specification or creating another parent. Carry a newly created issue link into later handoffs.

## Update and verify

An explicit request to update the identified issue authorizes that scoped edit.
A request to create the specification issue authorizes creation in the resolved
repository when no match exists. If that search finds an existing issue, show
the proposed update and obtain update authority unless already provided. A
request for a draft, review, or explanation does not authorize publishing. If
publishing intent is unclear, prepare the draft before asking about the write.

Before an authorized update, re-read the issue body and check for new or edited
comments. Reconcile changes since the initial read and preserve other people's
new information. Pause the affected write for a material conflict. Use an
available issue-tracker connector or CLI and edit only the intended fields.

Before an authorized create, repeat the matching-issue search to avoid a
duplicate created during drafting. Read back the returned issue and verify its
repository, body, and links. If creation times out or returns an uncertain result,
search for the issue before retrying. If the result cannot be established, report
the uncertainty and stop further creates until it is resolved.

Read an updated issue back too. Verify the target, preserved context, links
and metadata. For both creates and updates, check that a ready issue has one
current handoff consistent with the saved acceptance criteria. After an uncertain
update, read back before retrying. If access or verification fails, report what
is known and provide the draft; do not claim success or create a replacement.

If a required input or verification remains missing, ask explicitly for the exact issue link, decision, or access setup needed to continue. State what was saved and what is still unverified; do not ask for secrets in chat or treat missing verification as a pass.

Finish with the issue link or unpublished draft, a short summary of changes,
and any remaining questions. A small specification can go directly to
`implement-for-local-review`. Recommend `tickets-to-existing-spec` only when
several complete stages would make the work easier to implement and review.
Stop here unless the user already requested the next phase. Publishing child
tickets, implementation, and Git actions retain their own scope and authority.
