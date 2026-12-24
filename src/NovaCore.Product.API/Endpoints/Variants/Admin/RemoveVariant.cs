using NovaCore.Product.Application.Features.Products.Commands.RemoveVariant;

namespace NovaCore.Product.API.Endpoints.Variants.Admin;

public sealed class RemoveVariantEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove Variant API",
        "",
        "## User story",
        "As a catalog manager, I remove a variant from a product.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:manage`.",
        "- Route values: `id`, `variantId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/products/{id:guid}/variants/{variantId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid variantId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveVariantCommand(id, variantId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Variants (Admin)")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_RemoveVariant")
        .WithDisplayName("Remove Variant API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
