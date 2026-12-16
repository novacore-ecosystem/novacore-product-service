using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.DTOs;
using NovaCore.Product.Application.Features.Products.Queries.GetProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class GetProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/products/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetProductQuery(id);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<ProductDto>.Ok(result);
                })
            .WithTags("Products (Admin)")
            .RequirePermissions(ProductPermissions.Product.View)
            .WithSummary("Product_GetProduct")
            .WithDisplayName("Get Product API")
            .Produces<ApiResponse<ProductDto>>();
    }
}
