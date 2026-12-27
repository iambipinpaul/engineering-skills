# Bipin Paul’s Engineering Skills

Give your coding agent a task or an issue link. It can help you weigh a
design choice, write a spec or implement and test an agreed change.
**You review the local diff before committing.**

> **Before you start**
>
> [Install the plugin](#install) to get all eight skills. You can try it on its own.
> For the full workflow, we recommend
> [Andrej Karpathy’s guidelines and Matt Pocock’s skills](docs/dependencies.md#core-recommendations).
> [.NET and Aspire skills](docs/dependencies.md#technology-specific-recommendations)
> are optional.

## Install

**Codex CLI** · Run in a terminal.

```sh
codex plugin marketplace add iAmBipinPaul/engineering-skills
codex plugin add bipinpaul-engineering-skills@bipinpaul-engineering-skills
```

**Claude Code or GitHub Copilot CLI** · Enter one command at a time in chat.

```text
/plugin marketplace add iAmBipinPaul/engineering-skills
/plugin install bipinpaul-engineering-skills@bipinpaul-engineering-skills
```

[Claude Desktop](docs/installation.md#claude-desktop) ·
[VS Code](docs/installation.md#github-copilot-in-vs-code) ·
[Cursor](docs/installation.md#cursor) ·
[Other agents](docs/installation.md#other-agent-skills-hosts) ·
[Manual setup](docs/installation.md#manual-install)

## Try it

Start a new session and paste this prompt. No issue or build setup is needed.

```text
Use engineering-guidelines to plan retries for an invoice export.
The server may have accepted the invoice before we timed out.
How can we retry without sending it twice? Discussion only.
```

The agent should explain how to detect a duplicate and suggest a test
for the lost response. Your files stay untouched.

## Choose a skill

Start at the step you need. An agreed issue can go straight to implementation.

| Skill | When to use it |
| --- | --- |
| [engineering-guidelines](skills/engineering/engineering-guidelines/SKILL.md) | Agree on the outcome and how to verify it. |
| [grill-with-docs-for-review](skills/engineering/grill-with-docs-for-review/SKILL.md) | Resolve open design questions. *Optional.* |
| [spec-to-existing-issue](skills/engineering/spec-to-existing-issue/SKILL.md) | Draft a spec or update an issue with agreed decisions. |
| [tickets-to-existing-spec](skills/engineering/tickets-to-existing-spec/SKILL.md) | Propose smaller stages for approval. *Optional.* |
| [implement-for-local-review](skills/engineering/implement-for-local-review/SKILL.md) | Implement and verify one issue or stage. |
| [dotnet-browser-testing](skills/engineering/dotnet-browser-testing/SKILL.md) | Exercise a running .NET UI and capture screenshots. Try the [Blazor example](skills/engineering/dotnet-browser-testing/references/setup.md) without Chromium. |

**Local review** · Changes stay unstaged and uncommitted. Ask explicitly
to commit, push or start another stage.

[task-orchestration](skills/misc/task-orchestration/SKILL.md) coordinates tools,
workers and verification across the workflow.

[update-codex-skills](skills/misc/update-codex-skills/SKILL.md) refreshes
installed skills and plugins with the Codex CLI.

## Dependencies and wrappers

Choose any extras you need. The [setup guide](docs/dependencies.md#install-a-skill-plugin)
lists the commands for each agent.

- [Andrej Karpathy and Matt Pocock](docs/dependencies.md#core-recommendations) for design, testing and review
- [.NET and Aspire](docs/dependencies.md#technology-specific-recommendations) for APIs, Blazor, data, tests and app startup
- [External tools](docs/dependencies.md#external-tooling) for builds, formatting and issue tracking

When a workflow can’t load a skill it needs, the agent explains
[how to set it up and what can continue](docs/dependencies.md#when-a-skill-is-missing).
It asks before installing or enabling a plugin.

---

[Workflow examples](docs/workflow.md) ·
[Installation and updates](docs/installation.md) ·
[Testing the skills](docs/verification.md)
