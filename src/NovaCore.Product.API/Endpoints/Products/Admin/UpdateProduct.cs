using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.UpdateProduct;
using NovaCore.Product.Domain.Products.ValueObjects;
using NovaCore.Product.Domain.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record UpdateProductRequest(
    ProductData Product,
    string? Slug,
    bool IsFeatured);

public sealed class UpdateProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/products/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromBody] UpdateProductRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateProductCommand(
                        id,
                        request.Product,
                        request.Slug,
                        request.IsFeatured);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Products (Admin)")
            .RequirePermissions(ProductPermissions.Product.Manage)
            .WithSummary("Product_UpdateProduct")
            .WithDisplayName("Update Product API")
            .Produces<ApiResponse<bool>>();
    }
}
