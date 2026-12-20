using System.Net;
using System.Security.Claims;
using System.Xml.Linq;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.HtmlRendering;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace InvoiceChecks;

public class InvoiceListTests
{
    [Fact]
    public async Task ReaderSeesOnlyActiveInvoicesForTheirTenantAsync()
    {
        await using WebApplication app = await StartAppAsync("North", "invoices.read");
        using HttpClient client = app.GetTestClient();
        string[]? numbers = await client.GetFromJsonAsync<string[]>("/invoices");

        Assert.NotNull(numbers);
        Assert.Collection(numbers,
            first => Assert.Equal("N-01", first),
            second => Assert.Equal("N-02", second));

        string html = await RenderAsync(app, numbers);
        XElement list = XElement.Parse(html);
        Assert.Equal(numbers, list.Elements("li").Select(item => item.Value));
    }

    [Fact]
    public async Task SecondTenantSeesItsOwnInvoiceAsync()
    {
        await using WebApplication app = await StartAppAsync("South", "invoices.read");
        using HttpClient client = app.GetTestClient();
        string[]? numbers = await client.GetFromJsonAsync<string[]>("/invoices");

        Assert.NotNull(numbers);
        Assert.Equal("S-01", Assert.Single(numbers));
    }

    [Theory]
    [InlineData("North", null)]
    [InlineData("North", "reports.read")]
    [InlineData(null, "invoices.read")]
    public async Task DeniesAccessWithoutRequiredClaimsAsync(string? tenant, string? permission)
    {
        await using WebApplication app = await StartAppAsync(tenant, permission);
        using HttpClient client = app.GetTestClient();
        using HttpResponseMessage response = await client.GetAsync("/invoices");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task TenantWithoutInvoicesSeesEmptyStateAsync()
    {
        await using WebApplication app = await StartAppAsync("West", "invoices.read");
        using HttpClient client = app.GetTestClient();
        string[]? numbers = await client.GetFromJsonAsync<string[]>("/invoices");

        Assert.NotNull(numbers);
        Assert.Empty(numbers);
        string html = await RenderAsync(app, numbers);
        Assert.Equal("<p>No invoices</p>", html.Trim());
    }

    private static async Task<WebApplication> StartAppAsync(string? tenant, string? permission)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
        builder.Services.AddAuthorization();
        builder.Services.AddSingleton(_ =>
        {
            SqliteConnection connection = new("Data Source=:memory:");
            connection.Open();
            return connection;
        });
        builder.Services.AddDbContext<InvoiceDb>((services, options) =>
            options.UseSqlite(services.GetRequiredService<SqliteConnection>()));

        WebApplication app = builder.Build();
        await using (AsyncServiceScope scope = app.Services.CreateAsyncScope())
        {
            InvoiceDb db = scope.ServiceProvider.GetRequiredService<InvoiceDb>();
            await db.Database.EnsureCreatedAsync();
            db.Invoices.AddRange(
                new Invoice { Id = "N-02", Tenant = "North" },
                new Invoice { Id = "N-01", Tenant = "North" },
                new Invoice { Id = "N-03", Tenant = "North", Archived = true },
                new Invoice { Id = "S-01", Tenant = "South" });
            await db.SaveChangesAsync();

            // Make a missing OrderBy visible even when SQLite would return rows in ID order.
            await db.Database.ExecuteSqlRawAsync("PRAGMA reverse_unordered_selects = ON");
        }

        // Only the identity is simulated. The endpoint still enforces its policy.
        ClaimsIdentity identity = new("Fixture");
        if (tenant is not null)
        {
            identity.AddClaim(new Claim("tenant", tenant));
        }

        if (permission is not null)
        {
            identity.AddClaim(new Claim("permission", permission));
        }

        app.UseAuthentication();
        app.Use(async (context, next) =>
        {
            context.User = new ClaimsPrincipal(identity);
            await next(context);
        });
        app.UseAuthorization();
        app.MapInvoices();
        await app.StartAsync();
        return app;
    }

    private static async Task<string> RenderAsync(WebApplication app, string[] numbers)
    {
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        IServiceProvider services = scope.ServiceProvider;
        await using HtmlRenderer renderer = new(services, services.GetRequiredService<ILoggerFactory>());
        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            ParameterView parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
            {
                [nameof(InvoiceList.Numbers)] = numbers
            });
            HtmlRootComponent component = await renderer.RenderComponentAsync<InvoiceList>(parameters);
            return component.ToHtmlString();
        });
    }
}
