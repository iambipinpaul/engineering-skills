---
name: update-codex-skills
description: Update a named installed Codex skill, plugin, or marketplace, or refresh all installed skills when requested.
---

# Update Codex skills

Use the CLI for the user's active Codex home. In Windows PowerShell, use
`codex.cmd` if execution policy blocks the `codex` PowerShell shim. The refresh
needs access to the configured Git sources and write access to the Codex home.

At entry, use `task-orchestration` for summary writing only. If unavailable,
name it, report its status once and continue with a plain summary. For a
missing copy, link [Bipin Paul’s plugin setup](https://github.com/iAmBipinPaul/engineering-skills#install).
For a disabled plugin, give verified enable steps. Keep the update scope
unchanged. An uninstalled target is a result to report.

## Choose what to update

Read `codex plugin list --json` for installed IDs, versions, and enabled state.
Match those IDs to sources from `codex plugin marketplace list --json`. For an
all-skills request or a named skill, also check the active standalone skill
roots and their installer records. Include host-managed skills from the catalog.
Count each installation once and apply the user's exclusions before updating.

- For a named skill, identify its installation and owner. If several
  installations match and the request does not distinguish them, ask which one.
  Codex updates a plugin as a unit. If the user excluded a skill in the same
  plugin, leave that plugin in place and explain why.
- For a named plugin, update only that installed ID. If it is missing, check
  `codex plugin list --available --json`. Report an available-only match as
  uninstalled. If the lookup succeeds without a match, report it as unknown
  to those marketplaces. If the lookup fails, report what could not be checked.
- For a named marketplace, refresh its source and check its installed plugins.
- For a standalone or host-managed skill, use the matching instructions below.

## Refresh the selected sources

Skip explicitly excluded sources. For each shared marketplace, record the
versions, enabled state, and skill file hashes of unselected installed
plugins before any refresh or update. If a refresh or plugin update
would change an unselected installation, use a scoped alternative or skip
that operation and report what is blocked.

By default, run `codex plugin marketplace upgrade MARKETPLACE_NAME --json` once
per selected Git source. Use this named form for targeted requests and
exclusions. This refreshes the shared marketplace snapshot. Update only the
selected installed IDs. After the refresh and again after updates, check
unselected siblings against the original values. Stop work on that source
and report any unexpected change.

Use the bare `codex plugin marketplace upgrade --json` only for an unrestricted
refresh when every configured Git marketplace is in scope. A request for all
installed skills covers only marketplaces that supply installed plugins. Wait
for completion and retry only failed sources when useful. For local and
host-managed sources, go directly to the checks below.

If the selected `dotnet-agent-skills` marketplace from `dotnet/skills` hits
the Git clone timeout, retry with a command-only sparse checkout that includes
the marketplace manifests and published plugins.

```powershell
codex.cmd plugin marketplace upgrade dotnet-agent-skills -c "marketplaces.dotnet-agent-skills.sparse_paths=['.agents','.claude-plugin','.cursor-plugin','plugins']" --json
```

## Verify installed skills

- Compare each selected installed plugin with its configured Git or local source.
  If the versions match, compare the files under the plugin's
  declared skill paths. For an enabled plugin with a stale installed copy, run
  `codex plugin add PLUGIN@MARKETPLACE`. For a stale disabled plugin, use a
  supported update that preserves its disabled state. If the host only offers
  an operation that enables it, leave it disabled and report the pending update.
- After every Git or local plugin update, verify the installed version and
  enabled state. Compare the file list and contents under the declared skill
  paths with the source even when the version changed. Report any mismatch
  as an incomplete update.
- Check the versions supplied by the host for app-bundled or service-managed
  plugins. For standalone skills, use their recorded installer when it knows
  the upstream and can update within the requested scope. If its only operation
  also updates excluded skills, leave those installations alone and explain
  the limitation. Verify the result against its recorded source. Report a
  standalone installation with missing provenance or no supported update path.
- Report version changes, sources that were already current and anything you
  could not update or verify. Mention whether the current session needs to be
  reopened to see the updated skills.
