using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.SetDefaultVariant;

namespace NovaCore.Product.API.Endpoints.Variants;

public sealed class SetDefaultVariantEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/products/{id:guid}/variants/{variantId:guid}/default", async (
            [FromRoute] Guid id,
            [FromRoute] Guid variantId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetDefaultVariantCommand(id, variantId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Variants")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_SetDefaultVariant")
        .WithDisplayName("Set Default Variant API")
        .Produces<ApiResponse<bool>>();
    }
}
