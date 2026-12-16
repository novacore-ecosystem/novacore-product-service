using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.UpdateVariant;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Variants.Admin;

public sealed class UpdateVariantEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/products/{id:guid}/variants/{variantId:guid}",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
