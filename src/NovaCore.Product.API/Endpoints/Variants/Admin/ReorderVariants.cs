using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.ReorderVariants;

namespace NovaCore.Product.API.Endpoints.Variants.Admin;

public sealed record ReorderVariantsRequest(IReadOnlyList<Guid>? VariantIds);

public sealed class ReorderVariantsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/products/{id:guid}/variant-order",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
