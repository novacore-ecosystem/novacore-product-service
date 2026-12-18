using NovaCore.Product.Application.Features.Products.Commands.ReorderVariants;

namespace NovaCore.Product.API.Endpoints.Variants.Admin;

public sealed record ReorderVariantsRequest(IReadOnlyList<Guid>? VariantIds);

public sealed class ReorderVariantsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Reorder Variants API",
        "",
        "## User story",
        "As a user with the right permission, I can reorder variants.",
        "",
        "## Notes",
        "- Requires permission `product:manage`.",
        "- Route values: `id`.",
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
