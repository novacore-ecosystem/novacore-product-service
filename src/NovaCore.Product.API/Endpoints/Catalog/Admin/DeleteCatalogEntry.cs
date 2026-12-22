using NovaCore.Product.Application.Features.Catalog.Commands.DeleteCatalogEntry;

namespace NovaCore.Product.API.Endpoints.Catalog.Admin;

public sealed class DeleteCatalogEntryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Catalog Entry API",
        "",
        "## User story",
        "As a catalog manager, I delete a catalog entry that nothing uses.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:manage`.",
        "- Route values: `kind`, `id`.",
        "- An entry that products still use returns 409; deactivate it instead.",
        "- `kind` is the catalog name in the route, case insensitive: `categories`, `brands`, `tags`, `collections`, `options`, `specificationgroups`, `specifications`, `warranties`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/catalog/{kind}/{id:guid}", async (
            [FromRoute] string kind,
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteCatalogEntryCommand(
                CatalogKindRoute.Read(kind),
                id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Catalog (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_DeleteCatalogEntry")
        .WithDisplayName("Delete Catalog Entry API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
