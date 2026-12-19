using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Products.DTOs;
using NovaCore.Product.Application.Features.Products.Queries.SearchPublishedProducts;
using NovaCore.Product.Domain.Products.Enums;

namespace NovaCore.Product.API.Endpoints.Public;

public sealed class SearchPublicProductsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Public Products API",
        "",
        "## User story",
        "As a customer, I search the published products.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- Filter by `text`, `kind`, `brandId`, `categoryId`, `collectionId`, `tagId` and `isFeatured`; `language` selects translations. `page` starts at 1.",
        "",
        "## Values",
        "- `kind`: `Physical` | `Digital` | `Service` | `Subscription`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/public/products", async (
            [FromQuery] string? text,
            [FromQuery] ProductKind? kind,
            [FromQuery] Guid? brandId,
            [FromQuery] Guid? categoryId,
            [FromQuery] Guid? tagId,
            [FromQuery] Guid? collectionId,
            [FromQuery] bool? isFeatured,
            [FromQuery] string? language,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var filter = new ProductFilter(
                text,
                kind,
                BrandId: brandId,
                CategoryId: categoryId,
                TagId: tagId,
                CollectionId: collectionId,
                IsFeatured: isFeatured,
                Page: page ?? 1,
                PageSize: pageSize ?? 20);
            var query = new SearchPublishedProductsQuery(
                filter,
                language);
            var result = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<PublishedProductListItemDto>>.Ok(result);
        })
        .WithTags("Public")
        .AllowAnonymous()
        .WithSummary("Product_SearchPublicProducts")
        .WithDisplayName("Search Public Products API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<PublishedProductListItemDto>>>();
    }
}
