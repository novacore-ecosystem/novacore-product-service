using NovaCore.Product.Application.Features.Products.Commands.UpdateVariant;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Variants.Admin;

public sealed class UpdateVariantEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Variant API",
        "",
        "## User story",
        "As a catalog manager, I change a variant, including its pricing.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:update`.",
        "- Route values: `id`, `variantId`.",
        "- `variant` and its `pricing` are required.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/products/{id:guid}/variants/{variantId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid variantId,
            [FromBody] VariantData request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateVariantCommand(
                id,
                variantId,
                request);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Variants (Admin)")
        .RequirePermissions(ProductPermissions.Product.Update)
        .WithSummary("Product_UpdateVariant")
        .WithDisplayName("Update Variant API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
