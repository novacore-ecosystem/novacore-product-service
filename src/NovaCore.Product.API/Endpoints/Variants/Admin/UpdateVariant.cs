using NovaCore.Product.Application.Features.Products.Commands.UpdateVariant;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Variants.Admin;

public sealed class UpdateVariantEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Variant API",
        "",
        "## User story",
        "As a user with the right permission, I can update variant.",
        "",
        "## Notes",
        "- Requires permission `product:manage`.",
        "- Route values: `id`, `variantId`.",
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
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_UpdateVariant")
        .WithDisplayName("Update Variant API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
