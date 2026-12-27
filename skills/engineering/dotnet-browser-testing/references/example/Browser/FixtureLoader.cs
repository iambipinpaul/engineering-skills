using Meziantou.Framework.WebPlatform.Dom;

// Only this example's static GETs. No cookies, credentials, proxy, redirects or socket transports.
internal sealed class FixtureLoader(Uri origin, HttpClient client) : DocumentLoader
{
    private int _failures;

    public int Failures => _failures;
    public bool LoadedRuntime { get; private set; }
    public bool LoadedApp { get; private set; }
    public bool FoundFixture { get; private set; }

    public override async ValueTask<DocumentResource?> LoadAsync(DocumentRequest request, CancellationToken cancellationToken)
    {
        Uri url = new(request.Url);
        string path = url.AbsolutePath;
        if (request.Method != "GET" || !origin.IsBaseOf(url) || url.UserInfo != "" || url.Query != "" ||
            !(path == "/" || path.StartsWith("/_framework/") || path.StartsWith("/_content/Radzen.Blazor/")))
        {
            Interlocked.Increment(ref _failures);
            return null;
        }

        try
        {
            using HttpResponseMessage response = await client.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            HttpContent content = response.Content;
            if (path == "/")
            {
                string html = await content.ReadAsStringAsync(cancellationToken);
                if (!html.Contains("<meta name=\"fixture\" content=\"inventory-demo\">"))
                {
                    Interlocked.Increment(ref _failures);
                    return null;
                }

                FoundFixture = true;
            }

            byte[] bytes = await content.ReadAsByteArrayAsync(cancellationToken);
            if (bytes.AsSpan().StartsWith("\0asm"u8))
            {
                if (path.StartsWith("/_framework/dotnet.native."))
                {
                    LoadedRuntime = true;
                }
                else if (path.StartsWith("/_framework/App."))
                {
                    LoadedApp = true;
                }
            }

            return new DocumentResource(bytes)
            {
                Headers = [new("Content-Type", content.Headers.ContentType?.ToString() ?? "application/octet-stream")]
            };
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
        {
            Interlocked.Increment(ref _failures);
            return null;
        }
    }
}
