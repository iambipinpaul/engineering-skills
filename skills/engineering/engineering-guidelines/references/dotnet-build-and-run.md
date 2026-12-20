# .NET build and run

Prefer connected Rider build tools for agent-requested local .NET builds. This
is a build-tool preference within the current task: repository instructions,
explicit user choices, and existing authorization remain authoritative. Apply
build gates to implicit builds from run, test, and Aspire startup commands too.
Reuse approval already given; reading this reference grants no new authority.

## Build through Rider

1. Discover available IDE build tools and read their contracts. Verify that the
   connected Rider instance targets the selected checkout or worktree and can
   build the required solution/projects, configuration, framework, and runtime.
   A Rider instance open on another checkout cannot build this task's changes.
2. Complete required formatting and resolve active-session output locks before
   the final verification build. Coordinate builds that share outputs. For an
   Aspire-managed application, follow the lifecycle section below.
3. Use the matching IDE build action. With Rider/Air's `build_solution_start`,
   retain its returned session ID and poll `build_solution_state` until it
   completes. Other Rider integrations may expose different tools; follow their
   actual schemas rather than inventing parameters or CLI-style help flags.
4. Confirm completed success and inspect reported problems before running or
   testing the outputs. A start acknowledgment or a still-running session is
   not a successful build. Fix compilation failures and rerun affected checks;
   changing builders is not a repair for a source error.
5. Use the normal repository CLI build when Rider is unavailable, targets the
   wrong checkout, or cannot perform the required build. State the reason and
   retain the required scope, options, diagnostics, and approval gates. An IDE
   integration failure may justify this fallback; report its actual failure.

Keep required analyzers and other validation enabled. Preserve repository build
settings and upstream skills; this preference does not request CI changes,
tool installation, cache cleanup, or a new build wrapper.

## Run or test current outputs

After a successful Rider build, use the existing run/test workflow with its
supported no-build option when the selected outputs are current and match the
configuration, framework, runtime, and working tree. For standalone .NET apps,
this can be `dotnet run --no-build --project <project-path>` with the matching
options. Keep the existing launch profile and environment. An IDE run
configuration may also be used; verify how its before-launch build is routed.

Tests still need execution. Use a supported no-build test invocation only when
the matching test projects and dependencies were included in the successful
build. Building an AppHost or application alone does not establish that test
outputs exist. After further source changes, rebuild before reusing outputs.

## Start or update an Aspire application

For lifecycle work, check for `aspire-orchestration` from the `aspire`
plugin before touching a session. Apply it alongside the repository’s AppHost
instructions for session discovery, ownership, exact-target start/stop,
worktree isolation, environment, launch profiles, secrets, readiness and
cleanup. If unavailable, apply **Handle missing skills**, use established
repository guidance and pause any step that lacks essential lifecycle checks.

1. Inspect the selected AppHost and its existing session before building. Use
   its existing resource graph and project references to identify every output
   needed for the intended run. Build the AppHost and required project resources
   through Rider with matching settings.
2. Launch through the existing Aspire lifecycle using its already-built mode
   when supported. For an allowed CLI start, verify the installed command's
   options and use:

   ```text
   aspire start --no-build --non-interactive --apphost <filesystem-path>
   ```

   Resolve a pinned local Aspire tool through its local-tool runner, such as
   `dotnet tool run aspire -- start ...`, when appropriate. A missing bare
   `aspire` command does not prove that the repository's local tool is absent.
   Preserve the selected launch profile, environment, and required isolation.
   Use editor lifecycle tools when the lifecycle skill requires them; if their
   start action cannot skip building, report that limitation. Preserve the
   controller's ownership and refusal rules when choosing a fallback.
3. Confirm startup and use the normal Aspire readiness checks before interacting
   with resources. A successful Rider build does not prove runtime health.
4. For an agent-requested resource build while Aspire is running, release locks
   through the authorized lifecycle controls for affected resources, build with
   Rider, then start those resources and wait for readiness. Account for the
   whole output scope: a solution-only IDE build can touch other running
   resources and the AppHost. Preserve user-owned sessions; obtain missing
   authority if the required stop is outside the current authorization. Restart
   the AppHost through its normal lifecycle when AppHost changes require it.

`--no-build` skips the AppHost's startup build and restore; it is not a blanket
switch for every resource builder, rebuild command, or watch loop. Verify the
selected resource types and launch path before claiming that startup uses only
Rider-built outputs. Route explicit resource compilation through Rider when
supported, then use the normal resource start controls. If a required resource
command also builds, disclose that limitation instead of silently replacing
resource types or changing the orchestration model.

Preserve the user's watch and hot-reload workflow. Automatic runtime compilation
is separate from agent-requested builds. A requirement that every compilation
use Rider needs an explicit manual build/restart workflow; do not silently
disable watch, promise that hot reload uses Rider, or run competing builds.

## Report verification

Report the actual builder, target, configuration, and completed result. Keep
build success, test execution, and Aspire readiness separate. When reporting
timings, distinguish native build time from agent tool/polling overhead and
identify whether outputs were already current.

Sources: [Rider build process](https://www.jetbrains.com/help/rider/Build_Process.html),
[Aspire startup](https://aspire.dev/reference/cli/commands/aspire-start/),
and [Aspire watch and hot reload](https://aspire.dev/app-host/hot-reload-and-watch/).
