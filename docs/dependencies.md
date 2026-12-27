# Dependencies and wrappers

Try the [main plugin](installation.md) on its own. Add other skills
when they help with a decision or check. A wrapper is a local skill that
applies upstream guidance while keeping your project’s rules and review
steps in place.

[Core skills](#core-recommendations) · [.NET and Aspire](#technology-specific-recommendations) ·
[External tools](#external-tooling) · [Missing skills](#when-a-skill-is-missing)

## Install a skill plugin

Choose a row in the [core](#core-recommendations) or
[technology](#technology-specific-recommendations) table. Replace
`SOURCE` and `ID` with that row’s source and full plugin ID.
Add each source once per agent, then install only the plugins you need.

| Host | Add the source | Install a plugin |
| --- | --- | --- |
| Claude Code or Copilot CLI, in chat | `/plugin marketplace add SOURCE` | `/plugin install ID` |
| [Codex CLI](https://developers.openai.com/codex/cli/reference/), in a terminal | `codex plugin marketplace add SOURCE` | `codex plugin add ID` |
| Claude Desktop or VS Code | Add the source in the plugin browser as described in the [installation guide](installation.md). | Select the plugin named before `@` in that marketplace. |

For Cursor or another [supported host](installation.md#other-agent-skills-hosts),
use `npx skills@latest add SOURCE` and select individual skills. For manual
installs, follow the linked project’s instructions. Start a fresh session
and check the agent’s skill picker.

## Core recommendations

For the full workflow, use the [install commands for your agent](#install-a-skill-plugin)
with these two plugins.

| Why add it | Source | Plugin ID |
| --- | --- | --- |
| Karpathy’s principles for focused changes and verification | [multica-ai/andrej-karpathy-skills](https://github.com/multica-ai/andrej-karpathy-skills) | `andrej-karpathy-skills@karpathy-skills` |
| Matt Pocock’s design interviews, domain modeling, test-first development and review | [mattpocock/skills](https://github.com/mattpocock/skills) | `mattpocock-skills@mattpocock` |

**Andrej Karpathy’s guidelines.** The engineering wrapper looks for the
`karpathy-guidelines` skill. If it is unavailable, the agent says so and
uses the [local principles](../skills/engineering/engineering-guidelines/SKILL.md#apply-the-principles-within-the-task).
If you install the skill manually, copy the `karpathy-guidelines` folder
with its `SKILL.md`. A project `CLAUDE.md` alone does not register that skill.

**Matt Pocock’s skills.** The agent can select specialists such as `grilling`,
`domain-modeling`, `tdd` and `code-review` when relevant. You start Matt’s
native commands below by name. Our wrappers can perform the work directly
using project conventions and available guidance. For Matt’s own workflows,
invoke `setup-matt-pocock-skills` as described in his [per-project setup](https://github.com/mattpocock/skills#installation-30-second-setup).
See [when Matt’s other skills help](workflow.md#when-matts-other-skills-help).

| Local wrapper | Matt’s user-invoked command | What the wrapper does |
| --- | --- | --- |
| `grill-with-docs-for-review` | `grill-with-docs` | Reuse settled decisions and write agreed docs only within scope. |
| `spec-to-existing-issue` | `to-spec` | Use the project template and keep drafts separate from published issues. |
| `tickets-to-existing-spec` | `to-tickets` | Assess whether a split helps and get approval for the breakdown. |
| `implement-for-local-review` | `implement` | Verify the selected stage and leave the changes uncommitted for review. |

## Technology-specific recommendations

Choose by task and use the [install commands for your agent](#install-a-skill-plugin).
For example, start with the data plugin for an EF Core query review.
Add diagnostics if you also need to investigate runtime behavior.

| Work and example skill | Source | Plugin ID |
| --- | --- | --- |
| ASP.NET Core request validation with `dotnet-webapi` | [dotnet/skills](https://github.com/dotnet/skills/tree/main/plugins/dotnet-aspnetcore) | `dotnet-aspnetcore@dotnet-agent-skills` |
| Blazor UI and data loading with `author-component` or `fetch-and-send-data` | [dotnet/skills](https://github.com/dotnet/skills/tree/main/plugins/dotnet-blazor) | `dotnet-blazor@dotnet-agent-skills` |
| EF Core query reviews with `optimizing-ef-core-queries` | [dotnet/skills](https://github.com/dotnet/skills/tree/main/plugins/dotnet-data) | `dotnet-data@dotnet-agent-skills` |
| Runtime analysis with `analyzing-dotnet-performance` or `dotnet-trace-collect` | [dotnet/skills](https://github.com/dotnet/skills/tree/main/plugins/dotnet-diag) | `dotnet-diag@dotnet-agent-skills` |
| Test design with `code-testing` or runner issues with `run-tests` | [dotnet/skills](https://github.com/dotnet/skills/tree/main/plugins/dotnet-test) | `dotnet-test@dotnet-agent-skills` |
| AppHost startup, readiness and restarts with `aspire-orchestration` | [microsoft/aspire-skills](https://github.com/microsoft/aspire-skills) | `aspire@aspire-skills` |

For example, install the data plugin from the [.NET marketplace](https://github.com/dotnet/skills)
in Claude Code or Copilot CLI with these two prompts.

```text
/plugin marketplace add dotnet/skills
/plugin install dotnet-data@dotnet-agent-skills
```

For Codex, run these in a terminal instead.

```sh
codex plugin marketplace add dotnet/skills
codex plugin add dotnet-data@dotnet-agent-skills
```

For Aspire, the `aspire` plugin provides lifecycle guidance. The
[build workflow](../skills/engineering/engineering-guidelines/references/dotnet-build-and-run.md#start-or-update-an-aspire-application)
uses the project’s AppHost instructions when the lifecycle skill is missing.
See [external tooling](#external-tooling) to install the Aspire CLI.

### Browser checks for .NET

The main plugin includes [dotnet-browser-testing](../skills/engineering/dotnet-browser-testing/SKILL.md).
Its [Blazor and Radzen example](../skills/engineering/dotnet-browser-testing/references/setup.md)
uses the .NET 11 SDK and NuGet packages for a separate C# browser host.
The host runs Meziantou WebPlatform with managed WebAssembly. It needs
no Node.js, Playwright, Chromium or database. Keep browser packages out of
the app.

Optionally, use Matt Pocock’s `diagnosing-bugs` to isolate a failure.
The `dotnet-test` plugin’s `test-authoring` can turn a reproduction into
a regression test and `test-evidence` can check whether it catches the defect.

## External tooling

Check the target project’s instructions and existing installations first.
A design discussion can start without a local build environment.

| Task | What to install or connect |
| --- | --- |
| Clone a repository, inspect history or review a diff | Choose your OS on the [Git installation page](https://git-scm.com/install/), follow the installer or package manager steps and check `git --version`. |
| Read or publish issues | Connect your agent’s tracker integration to the target project. For GitHub, you can instead [install GitHub CLI](https://cli.github.com/) for your OS, run [`gh auth login`](https://cli.github.com/manual/gh_auth_login) and check `gh auth status`. Drafting from supplied information needs no tracker access. |
| Use the Codex commands or `update-codex-skills` | Choose your platform in the [Codex CLI guide](https://developers.openai.com/codex/cli/) or use `npm install -g @openai/codex` with Node.js and npm. Run `codex` to sign in. Check `codex plugin --help` in a terminal. |
| Build or test .NET code | Download the [.NET SDK](https://dotnet.microsoft.com/en-us/download) matching the project’s `global.json` or documented version. Install it for your OS and architecture, then check `dotnet --list-sdks`. The [runnable invoice test](verification.md#check-workflow-changes) uses .NET 11. |
| Run an Aspire app | If the project pins the [Aspire CLI](https://aspire.dev/get-started/install-cli/), run `dotnet tool restore`. Otherwise, you can install it globally with the .NET SDK using `dotnet tool install -g Aspire.Cli`. For container resources, also [install a container runtime](https://aspire.dev/get-started/prerequisites/). |

### Optional Rider build integration

[Install Rider](https://www.jetbrains.com/help/rider/Installation_guide.html)
with JetBrains Toolbox or the standalone installer and open the intended
solution. For an MCP-compatible agent and Rider 2025.2 or later, open
[Settings → AI → MCP Server](https://www.jetbrains.com/help/rider/mcp-server.html).
Review the requested access, enable the server and use **Auto-Configure**
for your client or follow the manual setup. Restart the client and check
that it can build the correct checkout. If no suitable integration is available,
use the project’s normal CLI build.

### C# formatting

Follow the project’s cleanup procedure first. If it uses
`csharp-style` or has no specified formatter, check the
[C# style workflow](../skills/engineering/engineering-guidelines/references/csharp-style.md).
If the repository already pins the tools, run `dotnet tool restore` and
keep its existing configuration.

For a new setup, follow the project’s approval rules. Create a local tool
manifest with `dotnet new tool-manifest` only if one is missing. This example
uses [BipinPaul.DotNet.CodeStyle 1.0.13](https://www.nuget.org/packages/BipinPaul.DotNet.CodeStyle/1.0.13),
which targets .NET 10. Use a compatible project-approved version.

```sh
dotnet tool install --local BipinPaul.DotNet.CodeStyle --version 1.0.13
```

When adopting the default configuration, review
[what initialization changes](https://github.com/iambipinpaul/BipinPaul.DotNet.CodeStyle#use)
before running `dotnet tool run csharp-style -- init`. It can update build
settings, agent instructions and style rules. Check the solution’s
`ReorderOnly` profile and the `JetBrains.ReSharper.GlobalTools` version in
the tool manifest. The [ReSharper CLI 2026.2.3.1](https://www.nuget.org/packages/JetBrains.ReSharper.GlobalTools/2026.2.3.1)
used by this example targets .NET 8. Check `dotnet --list-runtimes` for the
runtimes your tools require. Run `dotnet tool restore`, then preview the file
selection with `dotnet tool run csharp-style -- run --list`.

## When a skill is missing

A loaded workflow [checks the skills it needs](../skills/misc/task-orchestration/SKILL.md#handle-missing-skills)
before the affected step. If one is unavailable, the agent names it,
explains why it matters and gives a verified command or setup link when
available. For example, in Codex with the .NET marketplace already configured
you might see this message.

> I’m missing `optimizing-ef-core-queries` for the invoice query review.
> Install the `dotnet-data` plugin from `dotnet/skills` with
> `codex plugin add dotnet-data@dotnet-agent-skills`. I can still check
> the generated SQL against the project’s existing tests.

If a plugin is disabled, the agent explains how to enable it. It groups
verified options into one question and waits for your approval before
changing anything in your setup. You can approve all, select individual
plugins or skip them. The agent remembers your choice for the task and
explains any blocked check. A label edit won’t trigger a database plugin offer.

These notices come from the instructions in a loaded skill. If the entry
skill itself is missing from your agent, start with [installation](installation.md).

[Back to the README](../README.md)
