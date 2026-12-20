---
name: task-orchestration
description: Choose tools, models, reasoning effort, and useful delegation for discussion, exploration, and execution using the current agent's available capabilities. Use when coordinating work or when another skill requests this shared policy.
---

# Task orchestration

Keep the user's selected main agent responsible for scope, decisions, integration, and the final result. Select workers and reasoning effort for the actual work. This policy does not change the parent model, grant new permissions, or expand the request.

## Write for the reader

Give the main point first. Use plain, natural English, common words, and short
sentences. Keep the tone friendly, direct, and professional. Skip idioms and
filler. For technical work, use the exact names of APIs, commands, and code.
Briefly explain unfamiliar terms and keep the details the reader needs to act.

When editing a message, fix spelling and grammar while keeping the writer's
meaning and tone. For example, “i am checking why `GetInvoiceAsync` return null”
becomes “I’m checking why `GetInvoiceAsync` returns `null`.” Keep quoted source
text exact when the task calls for it.

## Apply guidance from the start

Treat this policy as active before loading its dependencies. Resolve skills by name through the host's catalog. Check the installed manifest and invocation policy for entries the catalog omits. Load only skills the host allows you to invoke. Reuse skills already active or being loaded for the task. Leave upstream files unchanged. Keep one execution strategy and work record for the task. This also applies when `engineering-guidelines` is the entry point and loads this policy.

Apply this policy during discussion, issue investigation, and planning as well as implementation. For software discussion, design, code exploration, implementation, or review, resolve and read `engineering-guidelines` before substantive work, subject to the loading rule above. That wrapper loads the original Karpathy guidance and applies the user's adaptations. Non-engineering work does not need the engineering wrapper.

When the user asks which Matt Pocock skill fits, or requests a workflow such
as a questionnaire, learning workspace, or handoff, resolve the installed
`engineering-guidelines` skill and consult its `references/matt-pocock-skills.md`
by task. For a non-engineering request, that reference is enough. If the
guide is missing, look up the skill and its invocation policy as described above. When a command is user-only or a skill
is unavailable, complete the requested deliverable with the tools you have.
Mention a limitation if it affects the result. Continue ordinary reports and
message edits directly.

Keep the requested phase intact. During discussion, investigate facts and present decisions for the user to settle. Give exploration workers read-only scope unless a separate action, such as recording agreed local docs, is already authorized. Neither delegation nor loading engineering guidance starts implementation or authorizes an issue update.

## Handle missing skills

At entry, check the shared skills the workflow calls for. As soon as the
task is clear, include specialists that materially help a specific decision
or check. Revisit the selection as the work changes. Give no setup notice
when those skills can load or for unrelated skills and tools.

- Check the host catalog and invocation rules. For an absent entry, check
  installed plugin manifests, enabled state and standalone copies.
  Leave user-only commands to the user and respect policy restrictions.
  Mention these limits only if they affect the result. If a lookup fails,
  report the uncertainty. None of these cases proves a skill is missing.
- Before the affected work, give one short notice for newly identified
  gaps, even when a fallback exists. Name each skill, its status and why
  it matters. Say what can proceed using a fallback or exactly which step
  is blocked. Workers report gaps to the main agent, who groups them by
  plugin. Keep setup advice out of drafts and issues.
- Name the verified provider. For a missing skill, give the host’s install
  command or a trusted setup link. For a disabled plugin, give verified
  steps to enable it. Use [this plugin’s setup](https://github.com/iAmBipinPaul/engineering-skills#install)
  for missing shared skills and the [provider and host guide](https://github.com/iAmBipinPaul/engineering-skills#dependencies-and-wrappers)
  for external skills. If the host or command is uncertain, link the
  relevant instructions. Never guess a source or command.
- Offer to act only after verifying the skill and owner in a trusted,
  configured marketplace and confirming the host supports the action.
  Skip offers for user-only, restricted or unverified skills. Ask one question
  for all options still needing approval. List each plugin once with its
  source, action and selected skills. Offer all, selected or none.
- Install or enable only what the user explicitly authorizes. Reuse existing
  approval and respect restrictions. Track each plugin's pending, approved
  or declined status across stages and workers. Do not ask again about the
  same choice in this task unless the user reopens it.
- Continue independent work while waiting. Use project conventions where
  sufficient. Pause only work that genuinely requires the missing capability.
  After an approved change, recheck that the host can load the skill before
  relying on it. Report any remaining gap, including a required restart.

## Choose an execution strategy

Identify the outcome, constraints, and how to check the result. Look for the
answer in the conversation and available evidence first. Ask a follow-up question
only when the answer would change what you say or do. Continue independent work
while waiting.

Keep small or tightly connected work local when a handoff adds no value. Delegate bounded, independent work when it improves speed, quality, or separation of context. Useful candidates include source gathering, isolated implementation, and independent review. Keep dependent edits in order. A short report does not need a team just because it uses this policy.

Keep concurrency and batch size within the capacity to inspect, integrate, and
verify the results. When completed work accumulates faster than it can be
checked, prioritize that review before starting another implementation batch.
Available worker slots alone are not a reason to produce more unchecked work.

Reassess the strategy when the kind of work changes: discussion, a design gap
check, specification writing, optional ticket planning, implementation, or
review. Choose for each piece of work, not a fixed model for an entire skill.
Formatting agreed decisions may need less reasoning than resolving an unclear
requirement in the same phase. A review of a risky change may need more reasoning
than its implementation. Each handoff carries agreed decisions, evidence, open
questions, and acceptance criteria so workers do not repeat settled interviews.

## Choose tools for the evidence needed

Select tools before assigning work, using the capabilities available in the current environment:

- Read issue bodies, comments, and linked decisions through an available tracker connector or CLI.
- Use local search and file reads for repository facts, and authoritative documentation for external or version-specific behaviour.
- Use browser or application inspection when the question depends on visible behaviour that source files alone cannot establish.
- Prefer a direct, reliable tool for a simple lookup. Use a worker when independent investigation or synthesis justifies the handoff.
- For repeated mechanical code changes, prefer a suitable existing semantic
  refactoring tool or deterministic transformation. Validate the transformation
  on representative and exceptional cases before applying it broadly, then
  inspect the diff and run the agreed checks. Choose direct edits when simpler;
  a small change does not require new tooling.

Give each worker the relevant tools, evidence sources, and permitted actions.
For a change with independent risks, consider a focused read-only review
while other checks run. For example, one reviewer can trace tenant isolation
while the coordinator checks the query count. Share only the relevant scope
and evidence. Keep small changes with the main agent.
Workers return open design choices and their evidence to the main agent.
The main agent checks earlier answers and asks any question that still matters.
Choose model capability and reasoning separately for each investigation.

## Select from actual capabilities

Use the current environment's model list, capability descriptions, supported reasoning controls, and known limits. Consult authoritative documentation only when a missing fact matters to the choice. Reuse this information within the task; refresh it when availability changes or a selection fails.

- Respect the user's explicit model, provider, budget, privacy, and effort constraints.
- Consider tool access, input types, context size, instruction following, and ability to handle the task's uncertainty and consequences.
- Prefer the least costly available option reasonably likely to meet the required quality. Include handoff time, duplicated context, retries, and verification in that judgement.
- Use documented capabilities and observed results. Model names, release dates, or marketing tiers alone do not establish suitability or price. Treat unknown cost or capability as unknown.
- Use only models and options actually exposed by the runtime. If selection or delegation is unavailable, do the work with the current agent and supported settings. Mention the limitation when it changes the expected approach.

Do not install providers, change account settings, or use a separate paid API just to obtain another model. Requesting a worker does not prove that the runtime used the requested settings; use returned information where available.

Apply model and effort choices to workers through the controls the host exposes.
Keep the selected main model unchanged. If a different main model would help,
explain that recommendation and the available host control without claiming a
switch occurred. When worker settings must be inherited, record that limitation;
do not invent per-phase settings.

## Choose reasoning separately

Select a supported reasoning level independently of the model. The following are relative needs, not fixed setting names:

| Work | Reasoning need |
| --- | --- |
| Clear extraction, formatting, or a mechanical edit | Modest reasoning with a direct completeness check. |
| Bounded implementation or source synthesis | Enough reasoning to check dependencies and relevant edge cases. |
| Ambiguous diagnosis, design trade-offs, or consequential review | Deeper reasoning, stronger evidence, and appropriate verification. |

Use the runtime's descriptions to map these needs to its available controls. If a control is absent, use its default without inventing a setting. Maximum effort is not the default for every worker. A small task with serious consequences may need more reasoning than a large mechanical task.

## Delegate with a complete brief

When a workflow requires context isolation, use a fresh worker without
inherited conversation history. Pass only the facts and permissions needed
for that assignment. Agree what the worker must verify and what it may return.
For an independent finding during local review, follow the limited brief,
return format and fallback in `implement-for-local-review`. These limits also
apply to the coordinator's checks, work record and final report.

For ordinary assignments, include the outcome, relevant evidence and decisions,
instructions or skills to read, owned files or read-only scope, permitted
actions, completion checks and expected return format. Pass the selected model
and effort through supported controls. Accept inherited context only when the
assignment permits it. Report inherited settings accurately.

Respect available concurrency. Coordinate shared contracts before editing, assign one writer per file at a time, and coordinate builds that share output files. Pass the same scope and permission limits to every worker, including any further delegation. Avoid repeating the worker's investigation while it runs; advance a different useful part of the task.

Unless a narrower return format applies, workers should return the result,
evidence or file references, checks run and remaining uncertainty. Keep raw
logs out of the main conversation unless needed to diagnose a failure.

Keep a compact work record for the main agent and each worker: assigned work, requested model and reasoning effort, runtime-confirmed settings when exposed, and outcome. Include further delegated work and failed or stopped attempts. Update the record when settings change, recording the reason, so the final report reflects what happened rather than only the initial plan.

## Verify and adapt

The coordinator inspects worker results, resolves conflicts, and checks the combined result against the requested outcome. A worker's success message alone is not verification. Use independent review when the risk or complexity warrants it.

If a check fails, investigate the evidence first. Improve the task brief, narrow the work, increase supported reasoning, or choose a more capable available worker when the failure indicates a need. Missing input, unavailable tools, and access failures need those gaps resolved; a stronger model cannot supply them. Avoid repeated identical retries without new evidence or a changed approach.

Finish or stop workers before a review handoff so they cannot keep changing the result.

## Report model use at handoff

At completion, local review, or a blocked handoff, include a short model-use report showing which model handled each part and at what reasoning effort. Include the main agent and every worker that ran, even for a small task. Keep this report outside client-facing artifacts and copy-paste blocks.

For multiple agents or settings, use a compact table:

| Work / agent | Model | Reasoning effort | Settings evidence | Outcome |
| --- | --- | --- | --- | --- |
| Main agent: coordination and verification | Runtime-reported model, or not exposed | Runtime-reported effort, or not exposed | Confirmed fields, or requested/inherited only | Completed, blocked, or stopped |
| Worker: assigned work | Runtime-reported model, or requested model marked unconfirmed | Runtime-reported effort, or requested effort marked unconfirmed | Identify which settings were confirmed | Result and relevant limitation |

Use actual values supplied by the runtime when available. Label each unconfirmed setting as requested, inherited, or not exposed. A configuration default or a worker's unsupported self-description does not establish what ran. Do not infer effort from task difficulty, response time, or model name. List a request that never started separately as not run.

Report model or effort changes with the work affected and a brief reason. For a task completed only by the main agent, one line with its model, reasoning effort, evidence status, and no subagents is enough. If the runtime exposes neither setting, state that directly; do not omit the report or invent values.
