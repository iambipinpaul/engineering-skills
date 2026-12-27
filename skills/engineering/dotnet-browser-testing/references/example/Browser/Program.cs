using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using Meziantou.Framework.WebPlatform.Dom;
using Meziantou.Framework.WebPlatform.Imaging;
using Meziantou.Framework.WebPlatform.JavaScript;
using Meziantou.Framework.WebPlatform.Scripting;
using Meziantou.Framework.WebPlatform.Wasm;

if (args.Length is < 1 or > 2 || !ushort.TryParse(args[0], out ushort port) || port == 0 ||
    (args.Length == 2 && args[1] is not ("--no-wasm" or "--expect-two")))
{
    Console.Error.WriteLine("Usage: Browser PORT [--no-wasm | --expect-two]");
    return 2;
}

Uri origin = new($"http://127.0.0.1:{port}/");
DirectoryInfo output = Directory.CreateTempSubdirectory("inventory-");
Console.WriteLine($"Evidence: {output.FullName}");
using StreamWriter report = File.CreateText(Path.Combine(output.FullName, "report.txt"));
using HttpClient client = new(new HttpClientHandler
{
    AllowAutoRedirect = false,
    UseProxy = false,
    UseCookies = false,
    AutomaticDecompression = DecompressionMethods.All
});
FixtureLoader loader = new(origin, client);
using WasmWebAssemblyRuntime? runtime = args.Contains("--no-wasm") ? null : new WasmWebAssemblyRuntime();
using JavaScriptScriptEngine engine = new(new JavaScriptScriptEngineOptions { Timeout = TimeSpan.FromSeconds(45) });
int errors = 0;
using BrowsingContext browser = new(new BrowsingContextOptions
{
    ScriptEngine = engine,
    WebAssemblyRuntime = runtime,
    DocumentLoader = loader,
    RenderingBackend = new ImagingRenderingBackend(),
    Viewport = new ViewportOptions { Width = 1280, Height = 850 },
    UnhandledScriptError = (_, _) => Interlocked.Increment(ref errors),
    ConsoleMessage = (_, message) =>
    {
        if (message.Level == ConsoleMessageLevel.Error)
        {
            Interlocked.Increment(ref errors);
        }
    }
});

Log($"{RuntimeInformation.OSDescription} {RuntimeInformation.ProcessArchitecture}, .NET {Environment.Version}");
Log($"WebPlatform {VersionOf<BrowsingContext>()}, JS {VersionOf<JavaScriptScriptEngine>()}, " +
    $"Imaging {VersionOf<ImagingRenderingBackend>()}, managed WASM {(runtime is null ? "disabled" : VersionOf<WasmWebAssemblyRuntime>())}");

int expectedRefreshes = args.Contains("--expect-two") ? 2 : 1;
Check[] steps =
[
    new("Probe typeof WebAssembly", "object", () => engine.Evaluate(browser.Window, "typeof WebAssembly").ToString()),
    new("Open / at 1280x850", "WASM runtime + App, Book and Pen, edits=0 refreshes=0", Startup)
    {
        Run = () => browser.Navigate(origin.AbsoluteUri),
        TimeoutSeconds = 90
    },
    new("Click Edit Book", "blank Name, no validation",
        () => DialogOpen() && NameInput()?.Value == "" && VisibleText("[role=dialog] [role=alert]") is null
            ? "blank Name, no validation" : "unexpected initial dialog state")
    {
        Run = () => Click("button", "Edit Book")
    },
    new("Submit blank name", "Name is required, Book and Pen, edits=0 refreshes=0",
        () => DialogOpen() && VisibleText("[role=dialog] [role=alert]") == "Name is required"
            ? $"Name is required, {Rows()}, {Counts()}" : "validation missing")
    {
        Run = () => Click("button", "Save"),
        Screenshot = "validation-1280.png"
    },
    new("Click Name and type Notebook", "Name focused with Notebook",
        () => NameInput() is { Value: "Notebook" } input && browser.Document.ActiveElement == input
            ? "Name focused with Notebook" : "focus or value mismatch")
    {
        Run = TypeName
    },
    new("Click Save", "dialog closed, Notebook and Pen",
        () => DialogOpen() ? "dialog open" : $"dialog closed, {Rows()}")
    {
        Run = () => Click("button", "Save"),
        Screenshot = "saved-1280.png"
    },
    new("Resize", "390x844, Notebook and Pen", () => $"{browser.Window.InnerWidth}x{browser.Window.InnerHeight}, {Rows()}")
    {
        Run = () => browser.Viewport = new ViewportOptions { Width = 390, Height = 844 },
        Screenshot = "saved-390.png"
    },
    new("Check totals", $"edits=1 refreshes={expectedRefreshes}", Counts)
];

int passed = 0;
foreach (Check step in steps)
{
    string actual = "no result";
    try
    {
        step.Run?.Invoke();
        using CancellationTokenSource deadline = new(TimeSpan.FromSeconds(step.TimeoutSeconds));
        while (true)
        {
            browser.EventLoop.PromoteDueTimers();
            await browser.EventLoop.RunUntilIdleAsync(deadline.Token);
            if (loader.Failures > 0 || errors > 0)
            {
                actual = "network or script error";
                break;
            }

            actual = step.Observe();
            if (actual == step.Expected || step.Run is null)
            {
                break;
            }

            await Task.Delay(20, deadline.Token);
        }

        if (actual == step.Expected && step.Screenshot is not null)
        {
            File.WriteAllBytes(Path.Combine(output.FullName, step.Screenshot), browser.TakeScreenshotAsPng());
        }
    }
    catch (OperationCanceledException)
    {
        actual = $"timeout ({actual})";
    }
    catch (Exception ex)
    {
        // At the process boundary, report any engine failure without leaking page text or URLs.
        actual = ex.GetType().Name;
    }

    if (actual != step.Expected)
    {
        bool blocked = !loader.FoundFixture;
        Log($"{(blocked ? "BLOCKED" : "FAIL")} {step.Action} | expected {step.Expected} | observed {actual}");
        return Finish(blocked ? 2 : 1);
    }

    Log($"PASS {step.Action} | expected and observed {actual} {step.Screenshot}".TrimEnd());
    passed++;
}

return Finish(0);

void Log(string message)
{
    Console.WriteLine(message);
    report.WriteLine(message);
}

int Finish(int code)
{
    int failed = code == 1 ? 1 : 0;
    Log($"Script/console errors: {errors}, failed requests: {loader.Failures}");
    Log($"Passed: {passed}, failed: {failed}, blocked: {steps.Length - passed - failed}");
    return code;
}

static string VersionOf<T>() =>
    typeof(T).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0];

string Startup() =>
    loader.LoadedRuntime && loader.LoadedApp && browser.Document.Url == origin.AbsoluteUri && !DialogOpen()
        ? $"WASM runtime + App, {Rows()}, {Counts()}" : "startup incomplete";

static bool Visible(Element element) =>
    element.CheckVisibility(new CheckVisibilityOptions { CheckOpacity = true, CheckVisibilityCss = true });

string? VisibleText(string selector) =>
    browser.Document.QuerySelectorAll<HtmlElement>(selector).Where(Visible).SingleOrDefault()?.InnerText.Trim();

bool DialogOpen() => browser.Document.QuerySelector("[role=dialog][aria-label='Edit item']") is { } dialog && Visible(dialog);

HtmlInputElement? NameInput() => browser.Document.QuerySelectorAll<HtmlInputElement>("input")
    .SingleOrDefault(input => input.ComputedName == "Name" && Visible(input));

// Return only recognized synthetic values. Never print arbitrary page text.
string Rows() => browser.Document.QuerySelectorAll<HtmlElement>("#inventory td")
    .Where(Visible).Select(cell => cell.InnerText.Trim()).ToArray() switch
{
    ["Book", "Pen"] => "Book and Pen",
    ["Notebook", "Pen"] => "Notebook and Pen",
    _ => "unexpected grid rows"
};

string Counts() => VisibleText("[role=status]") switch
{
    "Edits: 0 · Refreshes: 0" => "edits=0 refreshes=0",
    "Edits: 1 · Refreshes: 1" => "edits=1 refreshes=1",
    "Edits: 1 · Refreshes: 2" => "edits=1 refreshes=2",
    _ => "unexpected totals"
};

void Click(string role, string name)
{
    HtmlElement target = browser.Document.QuerySelectorAll<HtmlElement>("button,input")
        .Single(element => element.ComputedRole == role &&
            string.Equals(element.ComputedName, name, StringComparison.OrdinalIgnoreCase) && Visible(element));
    target.ScrollIntoView();
    DomRect bounds = target.GetBoundingClientRect();
    PointerInput mouse = browser.Input.Mouse;
    mouse.Move(bounds.X + (bounds.Width / 2), bounds.Y + (bounds.Height / 2));
    mouse.Down();
    mouse.Up();
}

void TypeName()
{
    Click("textbox", "Name");
    browser.Input.Keyboard.Type("Notebook");
}

internal sealed class Check(string action, string expected, Func<string> observe)
{
    public string Action { get; } = action;
    public string Expected { get; } = expected;
    public Func<string> Observe { get; } = observe;
    public Action? Run { get; init; }
    public int TimeoutSeconds { get; init; } = 10;
    public string? Screenshot { get; init; }
}
