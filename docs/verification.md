# Testing the skills

## Check workflow changes

Use the [workflow scenarios](../tests/workflow-scenarios.md) for behavior checks
after changing these instructions. They cover engineering handoffs, writing and
Codex updates. Run implementation cases in a temporary repository
and use supplied tracker responses for publication cases. Keep expected results
separate from the evaluator's inputs. Structural validation alone cannot
establish that an agent follows the intended boundaries.

For a runnable example, use the [.NET invoice scenario](../tests/workflow-scenarios.md#invoice-list-across-the-api-database-and-ui).
Use the .NET 11 SDK. With a compatible newer SDK, make sure both the .NET 11
and ASP.NET Core 11 runtimes are installed.
The project uses ASP.NET Core TestServer, an isolated SQLite database and
Blazor HTML rendering. No running database or browser is needed.

```text
dotnet test tests/dotnet/InvoiceChecks.csproj
```

## Layout

The seven skills follow the [Agent Skills specification](https://agentskills.io/specification).

The five skills under `skills/engineering/` and two under `skills/misc/`
share the same source across hosts. Keep each skill’s supporting files in
its own `references/` directory. The [readability research](research/human-first-code-skills.md)
explains the rationale behind the guidance.

| Host | Marketplace | Skill paths |
| --- | --- | --- |
| Claude Code, Claude Desktop and GitHub Copilot | [Claude marketplace](../.claude-plugin/marketplace.json) | [Plugin manifest](../.claude-plugin/plugin.json) |
| OpenAI Codex | [Codex marketplace](../.agents/plugins/marketplace.json) | [Plugin manifest](../.codex-plugin/plugin.json) |
| Cursor | [Cursor marketplace](../.cursor-plugin/marketplace.json) | Defined in the marketplace entry |

Keep the skill paths and plugin versions in sync across hosts. Check discovery
in an isolated profile and run the [workflow checks](#check-workflow-changes)
when changing a skill.

[Back to the README](../README.md)
