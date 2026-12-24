using NovaCore.Product.Application.Features.Products.Commands.SetDefaultVariant;

namespace NovaCore.Product.API.Endpoints.Variants.Admin;

public sealed class SetDefaultVariantEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Default Variant API",
        "",
        "## User story",
        "As a catalog manager, I choose the variant shown by default for a product.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:manage`.",
        "- Route values: `id`, `variantId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/products/{id:guid}/variants/{variantId:guid}/default", async (
            [FromRoute] Guid id,
            [FromRoute] Guid variantId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetDefaultVariantCommand(id, variantId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Variants (Admin)")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_SetDefaultVariant")
        .WithDisplayName("Set Default Variant API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
