# Run the Blazor and Radzen example

Use an authorized scratch directory. Copy [example](example/) there with
both projects and run the commands from the copy. This keeps build output
out of the plugin and the consumer's app. Each terminal starts in that copy.

Use the .NET 11 SDK (tested with 11.0.101, runtime 11.0.1) and NuGet access
or a populated cache. [App](example/App/App.csproj) uses standalone Blazor
WebAssembly, invariant globalization and Radzen.Blazor 11.2.2.
[Browser](example/Browser/Browser.csproj) is a separate console app with
WebPlatform 1.0.29, JavaScript 1.0.25, Imaging 1.0.28 and Wasm 1.0.13.
No Node.js, Playwright, Chromium, native Wasmtime or database is needed.

## Start or reuse the fixture

Follow repository permissions for restore, build and startup. These CLI
commands assume CLI builds and NuGet restore are allowed. Reuse matching
Release builds when available. With an existing fixture, skip its build and
startup and use its approved port. The browser host has no process controls.

```sh
dotnet build -c Release App
dotnet build -c Release Browser
dotnet run -c Release --no-build --no-launch-profile --project App -- --urls http://127.0.0.1:52741
```

Use an unused port and substitute it throughout. Wait for the listening
message. Check the root quietly from the second terminal. Require exit 0.

```sh
curl --noproxy '*' -fsS http://127.0.0.1:52741/ | grep -Fq '<meta name="fixture" content="inventory-demo">'
```

Only use the trusted synthetic fixture. A marker prevents accidental use
against another app. It cannot authenticate a server or redact a screenshot.

## Check the interaction

In the other terminal run the following command. It accepts only a port
on IPv4 loopback and starts a fresh session on each run.

```sh
dotnet run -c Release --no-build --project Browser -- 52741
```

Look for eight passes, zero failed requests and zero script or console
errors. The [runner](example/Browser/Program.cs) probes WASM, verifies the
runtime and app downloads, then clicks **Edit Book**. A blank **Save** must
leave the grid and counters unchanged and show **Name is required**. It
clicks **Name**, types **Notebook**, checks focus and value, saves, and
checks the closed dialog and exact grid rows at both widths. The
[component](example/App/Inventory.razor) counts in-memory edits and completed
grid reloads. Both must be one. This is a local edit, with no HTTP write.

Each run prints its private temporary directory. Review `report.txt`,
`validation-1280.png`, `saved-1280.png` and `saved-390.png` there. The
desktop viewport is 1280 × 850 and the narrow viewport is 390 × 844.
Inspect the results before sharing. Retain only the evidence needed for
review. Exit 0 requires every check to pass.

## Prove the checks can fail

Run each command separately. Both should exit nonzero.

```sh
dotnet run -c Release --no-build --project Browser -- 52741 --expect-two
dotnet run -c Release --no-build --project Browser -- 52741 --no-wasm
```

- `--expect-two` changes only the expected refresh count. Expect exit 1,
  seven passes and a failed assertion showing two expected versus one observed.
- `--no-wasm` omits the runtime. Expect exit 2, `undefined`, eight blocked
  checks, no interaction and no PNG. An unreachable fixture also blocks the
  page and dependent steps after the engine probe.

When done, use Ctrl+C **only** in a fixture terminal you started for this
check. Confirm its listener is gone. Leave a user-owned app running.
For manual review, open `/` in a fresh tab and repeat the rename at both
widths. Reload to reset the data.

## Adapt the host

Copy just `Browser` to an approved test location. Replace the fixture
contract (marker, boot assets, locators, expected states and screenshot
policy) with the target's. The [example loader](example/Browser/FixtureLoader.cs)
allows only local fixture GETs and forwards just the content type. It
rejects redirects and does not model sessions, security headers or APIs.
For another app preserve required response semantics, allow only the exact
approved origins, methods and paths, and check every redirect before
following it. Never forward ambient credentials. Disable screenshots until
the page is known to contain only safe data. Keep browser dependencies
out of production. See [compatibility and troubleshooting](compatibility.md)
for alternate engines and optional persistence checks.
