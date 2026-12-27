# Installation and updates

Choose one method for your agent. The `bipinpaul-engineering-skills`
plugin includes all eight [Agent Skills](https://agentskills.io) and their
references. Seven work across compatible agents. Only `update-codex-skills`
requires the Codex CLI. [Other skills and tools](dependencies.md) are separate.

[Codex](#openai-codex) · [Claude Code](#claude-code-and-github-copilot-cli) ·
[Copilot CLI](#claude-code-and-github-copilot-cli) · [Claude Desktop](#claude-desktop) ·
[VS Code](#github-copilot-in-vs-code) · [Cursor](#cursor) ·
[Other agents](#other-agent-skills-hosts) · [Manual install](#manual-install) ·
[Updates](#update-installed-skills)

## OpenAI Codex

With the [Codex CLI](dependencies.md#external-tooling), run these commands in a terminal.

```sh
codex plugin marketplace add iAmBipinPaul/engineering-skills
codex plugin add bipinpaul-engineering-skills@bipinpaul-engineering-skills
```

## Claude Code and GitHub Copilot CLI

In [Claude Code](https://code.claude.com/docs/en/discover-plugins) or
[Copilot CLI](https://docs.github.com/en/copilot/how-tos/copilot-cli/customize-copilot/plugins-finding-installing),
enter each command in the interactive prompt.

```text
/plugin marketplace add iAmBipinPaul/engineering-skills
/plugin install bipinpaul-engineering-skills@bipinpaul-engineering-skills
```

## Claude Desktop

In a local Claude Code session in [Claude Desktop](https://code.claude.com/docs/en/desktop#install-plugins),
open the plugin browser from **+** next to the prompt. Add
`iAmBipinPaul/engineering-skills` as a marketplace and install
`bipinpaul-engineering-skills`.

## GitHub Copilot in VS Code

In [VS Code](https://code.visualstudio.com/docs/agent-customization/agent-plugins#_configure-plugin-marketplaces),
open **Agent Customizations → Browse → Configure Marketplaces → Add Marketplace**.
Enter `iAmBipinPaul/engineering-skills`, then return to **Browse** and install
`bipinpaul-engineering-skills`. You can also append the repository to
`chat.plugins.marketplaces` in `settings.json`.

## Cursor

To install the skill folders for Cursor, run the [Vercel `skills` CLI](#other-agent-skills-hosts)
in the project and choose the skills you want.

```sh
npx skills@latest add iAmBipinPaul/engineering-skills -a cursor
```

## Other Agent Skills hosts

For [supported agents](https://github.com/vercel-labs/skills#quick-start),
use the Vercel `skills` CLI. Install [Node.js](https://nodejs.org/en/download)
22.20 or later with npm, plus [Git](dependencies.md#external-tooling). Run this in your project
and select the skills and agent. The default scope is the current project.

```sh
npx skills@latest add iAmBipinPaul/engineering-skills
```

## Manual install

Clone the repository.

```sh
git clone https://github.com/iAmBipinPaul/engineering-skills.git
```

Copy individual folders from `skills/engineering/` and `skills/misc/`
into your [agent’s skills directory](https://agentskills.io/clients).
Keep each `SKILL.md` with its supporting files. Include `task-orchestration`
with every workflow, `engineering-guidelines` for software work and
`grill-with-docs-for-review` for automatic design checks. For .NET UI checks,
copy `dotnet-browser-testing` with its entire `references/example/` folder.

## Check the installation

Start a fresh session. Look for `engineering-guidelines` in the skill
picker or ask your agent to [try the invoice example](../README.md#try-it).
For browser checks, confirm `dotnet-browser-testing` appears and follow the
[Blazor example setup](../skills/engineering/dotnet-browser-testing/references/setup.md).
If you selected individual folders, check the shared skills listed under
[manual install](#manual-install). If a workflow reports a missing specialist,
follow the [setup guide](dependencies.md#when-a-skill-is-missing).

## Update installed skills

In Codex, ask `$bipinpaul-engineering-skills:update-codex-skills` to update
a named skill, plugin or marketplace. The updater checks installed files
and verifies that unselected plugins on the same marketplace stayed unchanged.
To refresh this plugin directly, run both commands.

```sh
codex plugin marketplace upgrade bipinpaul-engineering-skills
codex plugin add bipinpaul-engineering-skills@bipinpaul-engineering-skills
```

On other hosts, refresh the marketplace and update the plugin. In Claude
Code, start with `/plugin marketplace update bipinpaul-engineering-skills`.
For the Vercel CLI, repeat the `add` command. For manual installs, pull the
repository and copy the updated folders.

[Back to the README](../README.md)
