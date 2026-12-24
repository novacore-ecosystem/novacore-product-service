using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Products.DTOs;
using NovaCore.Product.Application.Features.Products.Queries.SearchProducts;
using NovaCore.Product.Domain.Products.Enums;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class SearchProductsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Products API",
        "",
        "## User story",
        "As a catalog manager, I search products by text, status, kind, brand, category, collection or tag.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:view`.",
        "- `page` starts at 1.",
        "",
        "## Values",
        "- `kind`: `Physical` | `Digital` | `Service` | `Subscription`",
        "- `status`: `Draft` | `PendingApproval` | `Published` | `Hidden` | `Archived`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/products", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<ProductListItemDto>>>();
    }
}
