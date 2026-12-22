using NovaCore.Product.Application.Features.Catalog.Commands.SetCatalogActive;

namespace NovaCore.Product.API.Endpoints.Catalog.Admin;

public sealed class DeactivateCatalogEntryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Deactivate Catalog Entry API",
        "",
        "## User story",
        "As a catalog manager, I hide a catalog entry without deleting it.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:manage`.",
        "- Route values: `kind`, `id`.",
        "- `kind` is the catalog name in the route, case insensitive: `categories`, `brands`, `tags`, `collections`, `options`, `specificationgroups`, `specifications`, `warranties`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/catalog/{kind}/{id:guid}/deactivate", async (
            [FromRoute] string kind,
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetCatalogActiveCommand(
                CatalogKindRoute.Read(kind),
                id,
                IsActive: false);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Catalog (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_DeactivateCatalogEntry")
        .WithDisplayName("Deactivate Catalog Entry API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
