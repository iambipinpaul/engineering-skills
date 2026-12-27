# Compatibility and troubleshooting

## What was tested

The [original experiments](https://github.com/iambipinpaul/engineering-skills/issues/4)
used a separate standalone Blazor WebAssembly app with Radzen.Blazor 11.2.2
on Linux ARM64, SDK 11.0.101, .NET 11.0.1, Release, invariant globalization
and 1280 × 850. The 19 checks included routing, history, JS interop, grid
operations, a dropdown and dialog validation. These results describe that
fixture. The [bundled example](setup.md) runs a smaller scenario.

| Engine and versions | Observed outcome on that fixture |
| --- | --- |
| Direct C# WebPlatform 1.0.29, JavaScript 1.0.25, Imaging 1.0.28, WebPlatform.Wasm 1.0.13 | 19/19. Start here. Managed runtime, no native Wasmtime or browser install. |
| Direct C# 1.0.17, JavaScript 1.0.13, Imaging 1.0.15, WebPlatform.Wasmtime 1.0.11, native Wasmtime 48.0.2 | 19/19. Combining that adapter with core 1.0.29 failed to load the `Validate` override. |
| Hosted Playwright server 1.0.4, core 1.0.29, Playwright JS 1.64.1 | WASM startup failed, 18 blocked. A local server patch passed 19/19 for diagnosis only. |
| Chromium headless shell 161.0.8219.4 with Playwright Core 1.66.1 | 19/19 as a native reference. |

For non-WASM pages the hosted server above with JavaScript 1.0.25, Imaging
1.0.28 and a loopback loader passed 27/27 Bootstrap and 39/39 React checks.
The prebuilt Playwright.Tool 1.0.4 bundled core 1.0.10 with request interception
and passed 26/27 Bootstrap checks. A URL timeout and concurrent engine errors
remain unexplained. Recheck the actual versions and loader after upgrades.

## Isolate a failure

- **WASM unavailable.** On a new bridge page evaluate
  `await page.evaluate(() => typeof WebAssembly)`. The tested published
  bridge returned `"undefined"`. Its [server options](https://github.com/meziantou/Meziantou.Framework/blob/d1409b5fd299eb950d4dd07ec5c1bb5e7b795f66/src/Meziantou.Framework.WebPlatform.Playwright/PlaywrightServerOptions.cs#L7-L61)
  provided no runtime for [context creation](https://github.com/meziantou/Meziantou.Framework/blob/d1409b5fd299eb950d4dd07ec5c1bb5e7b795f66/src/Meziantou.Framework.WebPlatform.Playwright/Dispatchers/BrowserContextDispatcher.cs#L97-L125).
  Use the [direct runtime option](https://github.com/meziantou/Meziantou.Framework/blob/23a3e0e9d1f9ae672ee9acf157f2667dc7ec7ee5/src/Meziantou.Framework.WebPlatform/docs/scripting.md#webassembly).
  Keep the engine and runtime alive until after context disposal.
- **Startup stalls.** Verify the port, fixture marker, asset base path,
  response types and runtime and assembly bytes. A fallback HTML page can
  return 200 for missing WASM. Check blocked requests and script errors
  before changing timeouts. Avoid concurrent use of one engine.
- **A control won't respond.** Check the computed name (Radzen can uppercase
  text), visibility, overlay hit target and focus. Re-query after renders.
  Set `BrowsingContext.Viewport` for resizing. `window.resizeTo` can leave
  a top-level page unchanged. Verify dimensions in the PNG.
- **Only the managed run fails.** Reduce to one action in a fresh session.
  Report the failing state and what depends on it. Leave unsupported APIs,
  authentication, prerendering and exact fonts, SVG, scrollbars or pixel
  fidelity for a targeted native or developer check when needed.

## Optional persistence check

The separate HTTP experiment passed 23/23 with a loopback API and a new
SQLite file, plus 3/3 after reopening it read-only. To investigate similar
behavior with authorization, seed disposable rows, delay one read and
check loading, disabled Save and cancellation past the response. Exercise
404 and 503 independently. Count one successful PUT and one refresh GET
after a valid edit. Count later navigation separately. Stop your writer,
reopen read-only in a fresh process and confirm one recorded change and
unchanged row count. Remove only the owned fixture. Never point this check
at an existing database. Other providers and production services are unverified.
