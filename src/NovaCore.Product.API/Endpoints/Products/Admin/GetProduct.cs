using NovaCore.Product.Application.Features.Products.DTOs;
using NovaCore.Product.Application.Features.Products.Queries.GetProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class GetProductEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Product API",
        "",
        "## User story",
        "As a catalog manager, I read a product with variants, media, options, specifications and relations.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/products/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ProductDto>>();
    }
}
