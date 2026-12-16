using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.DTOs;
using NovaCore.Product.Application.Features.Products.Queries.SearchProducts;
using NovaCore.Product.Domain.Products.Enums;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class SearchProductsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/products",
                async (
                    [FromQuery] string? text,
                    [FromQuery] ProductKind? kind,
                    [FromQuery] ProductStatus? status,
                    [FromQuery] Guid? brandId,
                    [FromQuery] Guid? categoryId,
                    [FromQuery] Guid? tagId,
                    [FromQuery] Guid? collectionId,
                    [FromQuery] bool? isFeatured,
                    [FromQuery] int? page,
                    [FromQuery] int? pageSize,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var filter = new ProductFilter(
                        text,
                        kind,
                        status,
                        brandId,
                        categoryId,
                        tagId,
                        collectionId,
                        isFeatured,
                        page ?? 1,
                        pageSize ?? 20);
                    var query = new SearchProductsQuery(filter);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<PaginatedResult<ProductListItemDto>>.Ok(result);
                })
            .WithTags("Products (Admin)")
            .RequirePermissions(ProductPermissions.Product.View)
            .WithSummary("Product_SearchProducts")
            .WithDisplayName("Search Products API")
            .Produces<ApiResponse<PaginatedResult<ProductListItemDto>>>();
    }
}
