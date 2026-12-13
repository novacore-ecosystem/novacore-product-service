using NovaCore.Product.Application.Abstractions.Search;
using NovaCore.Product.Application.Features.Products.DTOs;

namespace NovaCore.Product.Application.Features.Products.Queries.SearchPublishedProducts;

public sealed class SearchPublishedProductsHandler(
    IProductSearch productSearch)
    : IQueryHandler<SearchPublishedProductsQuery, PaginatedResult<PublishedProductListItemDto>>
{
    public async Task<PaginatedResult<PublishedProductListItemDto>> Handle(
        SearchPublishedProductsQuery request,
        CancellationToken ct = default)
    {
        var filter = request.Filter with { Status = ProductStatus.Published };
        var page = await productSearch.SearchAsync(filter, ct);

        var items = page.Items
            .Select(x => PublishedProductListItemDto.From(x, request.Language))
            .ToList();

        return PaginatedResult<PublishedProductListItemDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
