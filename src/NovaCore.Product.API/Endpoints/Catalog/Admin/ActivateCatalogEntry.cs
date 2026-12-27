using NovaCore.Product.Application.Features.Catalog.Commands.SetCatalogActive;

namespace NovaCore.Product.API.Endpoints.Catalog.Admin;

public sealed class ActivateCatalogEntryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Activate Catalog Entry API",
        "",
        "## User story",
        "As a catalog manager, I show a catalog entry again.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:update`.",
        "- Route values: `kind`, `id`.",
        "- `kind` is the catalog name in the route, case insensitive: `categories`, `brands`, `tags`, `collections`, `options`, `specificationgroups`, `specifications`, `warranties`. Any other value returns 404.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/catalog/{kind}/{id:guid}/activate", async (
            [FromRoute] string kind,
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetCatalogActiveCommand(
                CatalogKindRoute.Read(kind),
                id,
                IsActive: true);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Catalog (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Update)
        .WithSummary("Product_ActivateCatalogEntry")
        .WithDisplayName("Activate Catalog Entry API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
