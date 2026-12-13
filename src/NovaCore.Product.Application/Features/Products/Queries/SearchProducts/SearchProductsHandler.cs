using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Products.DTOs;

namespace NovaCore.Product.Application.Features.Products.Queries.SearchProducts;

public sealed class SearchProductsHandler(
    IProductReadService productReadService) : IQueryHandler<SearchProductsQuery, PaginatedResult<ProductListItemDto>>
{
    public async Task<PaginatedResult<ProductListItemDto>> Handle(
        SearchProductsQuery request,
        CancellationToken ct = default)
    {
        var page = await productReadService.SearchAsync(request.Filter, ct);

        var items = page.Items
            .Select(ProductListItemDto.From)
            .ToList();

        return PaginatedResult<ProductListItemDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
