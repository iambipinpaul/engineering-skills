# Track an independent finding

Use this for a verified, actionable finding outside the current implementation
or review. Keep the fix for a separate request. A suspicion alone needs no ticket.

## Main agent

Respect the user's limits on drafts and tracker writes. Start one background
worker per distinct finding in a fresh context without conversation history.
Point it to the **Finding worker** instructions below. Give it only the
affected project and tracker, relevant rules, minimal evidence and expected
behaviour, the current work link if available, publication authority and a
private scratch location. Keep the full spec, chat, diff and unrelated user
data out of the brief.

Continue the requested implementation or review. Before handoff, collect the
worker's verified result. Check the tracker, project and issue identity using
the URL and limited metadata. Leave body verification to the worker. Keep
investigation details, draft text, search results and logs out of the main
context, including progress updates and the model-use report.

If the host cannot isolate the work, use only the evidence already available
to save a private draft outside the checkout when possible. Report the
isolation limitation. Leave further investigation and publishing for a
separate session. Never claim a draft was saved without checking it.

## Finding worker

Use read-only project access. Verify the evidence against the expected
behaviour. Do not change code, run the implementation workflow, edit the
current issue or start another worker.

1. Confirm the affected project's tracker and search for the same behaviour
   and reproduction conditions, including alternate wording. On either search,
   verify and reuse a matching open issue without editing it. If the search
   fails or the match is ambiguous, skip creation and follow step 4.
2. For a distinct finding, write a concise title, affected behaviour and
   location, reproduction steps, expected and actual results, supporting
   evidence, and a check that would demonstrate the fix. Link the current
   work item when available and appropriate for the audience. Remove secrets
   and private data. Leave unverified causes open. Filing a finding does
   not approve a design or make the issue ready for implementation.
3. Create one separate issue only with existing authorization for this
   project and action. Recheck for a match immediately before creating.
   Read back the issue and verify project, body and link. If the outcome
   is uncertain, reconcile against the tracker before considering another
   write. Stop while the result is unknown, even after an empty search.
4. When publication is unauthorized, blocked or uncertain, save the
   ready-to-file draft from step 2 privately outside the checkout when
   permitted and verify the file. If saving fails, report the blocker.
   Mark an uncertain write for reconciliation before anyone retries.

Return only the verified issue number, title and URL, or a brief blocker with
the verified draft location when available. If the evidence fails verification,
return just that status. Finish without asking the main agent to approve
publication or work on the finding.
