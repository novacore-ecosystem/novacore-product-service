using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.SetBundleItems;

namespace NovaCore.Product.API.Endpoints.Variants.Admin;

public sealed record SetBundleItemsRequest(
    IReadOnlyList<BundleLineInput>? Items);

public sealed class SetBundleItemsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/products/{id:guid}/variants/{variantId:guid}/bundle",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] Guid variantId,
                    [FromBody] SetBundleItemsRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetBundleItemsCommand(
                        id,
                        variantId,
                        request.Items ?? []);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Variants (Admin)")
            .RequirePermissions(ProductPermissions.Product.Manage)
            .WithSummary("Product_SetBundleItems")
            .WithDisplayName("Set Bundle Items API")
            .Produces<ApiResponse<bool>>();
    }
}
