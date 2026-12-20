# Matt Pocock's skills by task

Choose by the outcome the user wants. Where a plugin workflow is listed,
use it to keep the agreed issue, local review point, and repository rules.
Use existing authority for file edits, tracker changes, commits, and publishing.
A draft stays a draft. A routine task can use Karpathy's principles directly.

**As needed** means the agent can start the skill. **On request** means the
user starts Matt's command by name. **Plugin workflow** means a local skill
handles the same task. Matt's corresponding command is also user-invoked.
If the host catalog omits a skill, check its entry in the installed plugin
manifest and its invocation policy.

A request in ordinary language establishes what to deliver. If the host
reserves a skill command for the user, leave that command to them. Use the
available tools and guidance to do the requested work. For example, draft
the supplier's questionnaire or map the dependencies between design decisions
in chat. Give the host command if the user asks for the native workflow or
needs a feature only it provides. Describe which approach you actually used.

## Discover and design

| Skill | How it starts | When to use it here |
| --- | --- | --- |
| `ask-matt` | On request | The user wants help choosing among Matt's workflows. Explain the best fit and name the plugin wrapper when one exists. A request for advice ends with the recommendation. |
| `grill-with-docs` | Plugin workflow | Use `grill-with-docs-for-review` for a design question whose answer changes the work. Carry settled decisions forward and record them when local docs are in scope. |
| `grilling` | As needed | The interview method inside the design check. Investigate facts first, then ask about choices the user can settle. |
| `grill-me` | On request | The user wants an interview about an idea, with the decisions kept in the conversation. |
| `domain-modeling` | As needed | A project term is ambiguous or the team is deciding what a business rule means. Compare a concrete case with the code, use the project's glossary, and record a lasting design choice in an architecture decision record (ADR) when warranted. |
| `research` | As needed | Investigate a question using primary sources and produce a cited Markdown note in the project's usual location. An ordinary lookup or a chat-only answer can cite the source directly in the reply. |
| `prototype` | As needed | People need to try a state change or compare interfaces. Keep the demo disposable, then bring their choice and an acceptance example back to the work. Keep branch capture and issue updates within the requested scope. |
| `codebase-design` | As needed | A caller must know too many details, or a business rule is scattered across methods. Look for an interface that a maintainer can understand and test through the caller. |
| `wayfinder` | On request | Use when the user requests a map of interdependent decisions for discovery that spans sessions. Each ticket answers a question. In a draft, show the map in the reply. Create or change tracker issues and push research branches only within the agreed scope. Once the decisions are settled, use the spec workflow. |

## Plan, build, and review

| Skill | How it starts | When to use it here |
| --- | --- | --- |
| `setup-matt-pocock-skills` | On request | The user wants to configure a project's tracker, labels, or domain docs for Matt's workflows. Reuse existing project conventions. A missing upstream setup file alone is no reason to run setup. |
| `triage` | On request | The user asks to assess incoming issues or external PRs. Use the project's tracker roles and labels. A read-only assessment returns findings. |
| `to-spec` | Plugin workflow | Use `spec-to-existing-issue` to turn agreed decisions into a specification, preserving any existing issue and the user's draft or publication request. |
| `to-tickets` | Plugin workflow | Use `tickets-to-existing-spec` to split agreed work into independently reviewable stages when that helps. Reuse matching children and publish the approved breakdown. |
| `implement` | Plugin workflow | Use `implement-for-local-review` for one agreed issue or stage. Verify the complete stage and leave the diff ready for local review. |
| `implement-spec` | On request | For an explicitly requested whole-spec integration workflow across dependent tickets. If the user wants each stage to stop for local review, keep using the stage wrapper. Use the agreed scope for branch integration, PR creation, and ticket closure. |
| `diagnosing-bugs` | As needed | A bug is intermittent, a performance regression is unexplained, or the cause is unclear. Find a repeatable signal, narrow the cause, and check the fix against it. |
| `tdd` | As needed | For test-first work, prove one observable behavior at a time through the public interface. Follow repository rules for running tests. |
| `code-review` | As needed | Compare the requested changes with their specification and project standards. Local stage reviews use the recorded stage baseline. Standalone reviews report findings against the requested baseline and scope. |
| `pr` | As needed | The user needs a pull request body. Describe the change, show verification evidence, and explain merge risk. Return a draft when that is the requested output. |

For a standalone review of work in progress, use `git diff <base>` for the net
tracked changes. Also inspect `git diff --cached HEAD` and `git diff` when
both layers are in scope. An unstaged fix can hide a staged defect in the net
diff. Read relevant new files listed by `git ls-files --others --exclude-standard`
separately. Keep a committed branch or pull request review scoped to its commits.

## Improve the workflow or help a person

| Skill | How it starts | When to use it here |
| --- | --- | --- |
| `improve-codebase-architecture` | On request | Survey a subsystem where changes are difficult. Produce a temporary HTML report comparing the current design with the proposed options, then explore the candidate the user selects. |
| `retro` | On request | The user requests a retrospective on a session. Use actual rework, missed checks, or time spent finding a rule to recommend improvements. Try the chosen fix against the original case. |
| `handoff` | On request | The user wants another session or agent to pick up the work. Write a temporary handoff with the next step, suggested skills, and links to existing decisions, including any local review baseline. |
| `to-questionnaire` | On request | The user wants a questionnaire for someone who holds missing facts or decisions. Tailor the Markdown draft to that person's role and the answers the user needs. |
| `wait-what` | On request | The user wants the last explanation restated. Lead with the main point, use plain English, and keep the project's exact terms. |
| `teach` | On request | The user wants a learning workspace and practice with a topic. Use a focused lesson and an exercise. An ordinary question can be answered directly. |
| `wizard` | As needed | The user needs an interactive Bash guide for manual steps only they can perform, such as configuring a third-party dashboard. Tailor it to the actual task and environment. |
| `writing-for-agents` | As needed | The deliverable is a skill, agent instruction file, or linked guidance. Write clear triggers and place detailed procedures where the agent needs them. |

These routes cover the skills declared in the installed 1.3.2 plugin. Check
the installed manifest and skill instructions when names or behavior change.
