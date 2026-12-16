using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.DeleteProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class DeleteProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/products/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new DeleteProductCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Products (Admin)")
            .RequirePermissions(ProductPermissions.Product.Manage)
            .WithSummary("Product_DeleteProduct")
            .WithDisplayName("Delete Product API")
            .Produces<ApiResponse<bool>>();
    }
}
