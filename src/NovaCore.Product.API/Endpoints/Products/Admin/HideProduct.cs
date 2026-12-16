using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.HideProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class HideProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/products/{id:guid}/hide",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new HideProductCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Products (Admin)")
            .RequirePermissions(ProductPermissions.Product.Publish)
            .WithSummary("Product_HideProduct")
            .WithDisplayName("Hide Product API")
            .Produces<ApiResponse<bool>>();
    }
}
