using NovaCore.Product.Application.Features.Catalog.Commands.RemoveOptionValue;

namespace NovaCore.Product.API.Endpoints.Options.Admin;

public sealed class RemoveOptionValueEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove Option Value API",
        "",
        "## User story",
        "As a catalog manager, I remove a value from an option.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:manage`.",
        "- Route values: `id`, `valueId`.",
        "- A value that a product offers returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/catalog/options/{id:guid}/values/{valueId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid valueId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveOptionValueCommand(id, valueId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Options (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_RemoveOptionValue")
        .WithDisplayName("Remove Option Value API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
