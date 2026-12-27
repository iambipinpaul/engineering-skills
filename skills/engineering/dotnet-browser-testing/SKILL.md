---
name: dotnet-browser-testing
description: Exercise a running .NET web UI for interaction, navigation, layout or browser-dependent debugging. Use direct C# Meziantou WebPlatform with managed WebAssembly for Blazor, assert visible state changes and capture sanitized screenshots without Chromium.
---

# Test a running .NET UI

Choose one user action and an observable outcome that could prove it wrong.
For a rename, check the original rows, validation on blank input, the saved
row and the number of writes and refreshes. Skip browser work for unrelated
changes. Keep unit, bUnit, integration and required end-to-end tests. Reuse
the repository's browser harness where required.

## Choose the target and engine

- Apply `engineering-guidelines` and the project's restore, build, test and
  startup rules, including implicit builds. A request to plan a check grants
  no permission to run it. Reuse current outputs when appropriate.
- Prefer an authorized, ready frontend. For Aspire, use `aspire-orchestration`
  when available and the AppHost instructions. Match the worktree and
  session, resolve the frontend resource endpoint, check its health and
  confirm the intended page. Don't use a dashboard login URL as the target.
  Respect user-owned processes, ports, profiles and hot reload. Record what
  you start and stop only those processes, even on failure or cancellation.
- For Blazor WebAssembly, start with the [direct C# example](references/setup.md).
  Keep its host separate from production projects. The optional hosted
  Playwright bridge can suit pages without WASM. Check the
  [tested combinations and troubleshooting notes](references/compatibility.md)
  before assuming a feature works. Use a native browser when requested,
  required, or needed for an unsupported feature or visual fidelity.
  A successful managed run needs no routine Chromium repeat.

## Exercise the page

1. Use a fresh context, cookies and storage. Allow only approved application
   and asset origins, including scheme and port. Check redirects too.
   Use synthetic inputs. Confirm authority for writes and any cleanup.
   Keep optional persistence checks on disposable data.
2. Probe `typeof WebAssembly` for a WASM page. Verify successful runtime
   and assembly loads, then click a real control and observe a C# state
   change before relying on the session. HTTP success, prerendered text
   and a screenshot alone cannot establish interactivity.
3. Prefer role and accessible name or label. Scroll into view, click with
   the pointer, check focus, type with the keyboard and inspect the value.
   Pump the event loop under a deadline for each expected change. Never
   edit the DOM, invoke a component method or sleep to simulate success.
4. Assert the actual outcome. For navigation check URL and visible content,
   including deep links and history when relevant. For asynchronous work
   check accessible loading, disabled actions, empty/error states and late
   responses after cancellation. Count requests within the action, before
   navigation or retries. Check script errors and failed requests.
5. Use only safe fixture content for captures. Omit a capture if credentials,
   personal data or tokens could be visible. Inspect PNGs before sharing.
   Keep raw URLs, query strings, headers, bodies, console text and exceptions
   out of reports and traces. Prefer counts, status codes and safe labels.

## Return evidence

Report engine and package versions, runtime, OS/architecture, viewport,
actions, expected and observed state, sanitized errors and paths to desktop
and narrow captures. Count passed, failed and blocked checks separately.
Stop dependent steps at a missing capability or failed prerequisite. Separate
application defects from engine limitations and unknown causes. Never claim
Chromium coverage from WebPlatform.

When available, give `diagnosing-bugs` the smallest repeatable failing action,
`test-authoring` the behavior to protect in the project's tests, and
`test-evidence` the specific defect and test results to assess. Keep their
normal permission boundaries. For local visual review give the developer the
route, synthetic starting state, actions and remaining checks in their usual
browser.
