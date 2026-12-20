# C# style workflow

Read the target repository's cleanup instructions first. For a review-only
request, inspect the code and any existing results. For edits, check the
repository's approval rules before running cleanup, builds, or tests. Reuse
approval already given for the action.

When the repository specifies a cleanup procedure, follow its tool, profile,
file scope, and verification steps. For example, if it uses Rider, confirm the
connection points to the selected checkout, run the required profile on the
task files when authorized, and inspect the result and diff. A successful run
completes cleanup. Continue to the authorized checks. If the tool is unavailable
or fails, follow the repository's fallback rules and report the actual result.

Use the steps below when the repository specifies `BipinPaul.DotNet.CodeStyle`
(`csharp-style`), selects it as the fallback for this case, or leaves the
cleanup tool unspecified. Apply any repository-specific options.

## Resolve csharp-style and its configuration

Inspect the solution, applicable `.editorconfig`, solution `.DotSettings`,
`Directory.Build.props`, `.csharp-style.json`, and local tool manifest. Use their
actual spacing, naming, language-version, and member-order rules rather than
copying a second rule catalog into this skill. When adopting the tool's baseline,
use its current templates and review compatibility with the project's C# version.

- Prefer the repository's pinned local tool. If declared but not restored, run
  `dotnet tool restore` with existing authority. Invoke a local installation
  through `dotnet tool run csharp-style -- run`; a missing bare `csharp-style`
  command does not prove the local tool is absent.
- If no local declaration exists, check for a working global installation before
  installing another copy. Do not silently upgrade either installation.
- If missing, install the tool when existing authorization and repository policy
  allow it. Prefer a repository-local manifest and
  `dotnet tool install --local BipinPaul.DotNet.CodeStyle --version <version>`;
  select a compatible version using the repository's dependency policy. Create
  a manifest only if needed, preserving existing entries. Use global installation
  only when that scope is authorized. If installation is restricted, ask for the
  specific permission or provide the concrete install command for the user.
- Before a full run, verify a pinned local `JetBrains.ReSharper.GlobalTools`
  declaration and matching `ReorderOnly` profile. If ReSharper is undeclared,
  resolve its installation, version, and scope under the same authorization
  rules above; restore declared tools without upgrading. Do not rely on the
  command's unversioned automatic ReSharper installation to make that decision.
  Inspect any resulting manifest diff. A runtime, package-feed, or restore
  failure remains an unmet prerequisite; report the actual error instead of
  treating it as successful setup.
- Installing/restoring tools is separate from adopting configuration. When setup
  is in scope, inspect `csharp-style init` and the proposed configuration changes
  before applying them. It can merge rules that override existing settings and
  modify `AGENTS.md`, build properties, and tool manifests. Reuse existing setup;
  resolve missing setup or conflicting rules with a concrete proposal when it is
  outside the authorized change. Do not use `init --force` as a routine fix.

## Format before the verification build

After the implementation edits finish, run **`csharp-style run`** on the
approved scope. The default includes member reordering followed by formatting.
Use `--no-reorder` only for an explicitly requested exception, such as a slow
system; older tool guidance recommending that flag is not this default.

1. Confirm the target solution and task files with `csharp-style run --list`
   using the same solution, base, and exclude options intended for the real run.
   Use the local-tool runner above when appropriate. Default discovery includes
   staged, unstaged, and untracked C# files, including unrelated user work. Use
   exclusions or an isolated copy when needed to preserve that work. When edits
   share a file, review and apply only authorized changes; do not stash/reset
   user changes just to run the formatter.
2. Include committed task edits when applicable using the recorded review base,
   and account separately for new untracked files: the tool's `--base` discovery
   does not include them. Check the list against the task's actual C# files and
   exclusions. A zero-file run is not evidence that changed code was formatted.
   Whole-repository normalization with `--all` needs that scope to be requested.
3. Run the full command on the verified scope and inspect its exit status,
   diagnostics, and diff, including member moves and configuration changes.
   Address relevant manual-fix diagnostics; preserve behaviour and user work.
4. Run the required verification build and affected tests on the formatted code,
   following [.NET build and run](dotnet-build-and-run.md) for build routing and
   reuse of matching outputs.
   If later fixes change C# code, repeat formatting and affected verification.
   Earlier diagnostic builds or test-first runs are fine; the final verified
   state must include the formatting pass.

Report the command, scope, and actual result with the build/test evidence. If
setup or formatting is blocked or fails, keep the style check incomplete. A
successful build, skipped reorder pass, or manual formatting is not evidence
that the full command passed; record any user-authorized exception explicitly.

Sources: [tool documentation and templates](https://github.com/iambipinpaul/BipinPaul.DotNet.CodeStyle),
[.NET local tools](https://learn.microsoft.com/en-us/dotnet/core/tools/local-tools-how-to-use),
and [tool installation](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-tool-install).
