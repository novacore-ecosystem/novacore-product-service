using NovaCore.Product.Application.Features.Products.Commands.ReorderVariants;

namespace NovaCore.Product.API.Endpoints.Variants.Admin;

public sealed record ReorderVariantsRequest(IReadOnlyList<Guid>? VariantIds);

public sealed class ReorderVariantsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Reorder Variants API",
        "",
        "## User story",
        "As a catalog manager, I set the display order of a product's variants.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:manage`.",
        "- Route values: `id`.",
        "- Send the variant ids in the order you want.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/products/{id:guid}/variant-order", async (
            [FromRoute] Guid id,
            [FromBody] ReorderVariantsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ReorderVariantsCommand(
                id,
                request.VariantIds ?? []);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Variants (Admin)")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_ReorderVariants")
        .WithDisplayName("Reorder Variants API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
