using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;

namespace InvoiceChecks;

internal static class InvoiceEndpoint
{
    public static void MapInvoices(this WebApplication app)
    {
        app.MapGet("/invoices", (InvoiceDb db, ClaimsPrincipal user, CancellationToken cancellationToken) =>
        {
            string tenant = user.FindFirst("tenant")!.Value;
            return db.Invoices
                .Where(invoice => invoice.Tenant == tenant && !invoice.Archived)
                .OrderBy(invoice => invoice.Id)
                .Select(invoice => invoice.Id)
                .ToListAsync(cancellationToken);
        }).RequireAuthorization(policy => policy
            .RequireAuthenticatedUser()
            .RequireClaim("tenant")
            .RequireClaim("permission", "invoices.read"));
    }
}

internal sealed class InvoiceDb(DbContextOptions<InvoiceDb> options) : DbContext(options)
{
    public DbSet<Invoice> Invoices => Set<Invoice>();
}

internal sealed class Invoice
{
    public required string Id { get; set; }
    public required string Tenant { get; set; }
    public bool Archived { get; set; }
}
