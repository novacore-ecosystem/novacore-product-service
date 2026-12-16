using NovaCore.BuildingBlock.Application.Abstractions.Common;
using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Abstractions.Search;
using NovaCore.Product.Domain.Products;

namespace NovaCore.Product.Infrastructure.Search;

public sealed class DatabaseProductSearch(
    IProductReadService productReadService) : IProductSearch
{
    public async Task<PaginatedResult<ProductItem>> SearchAsync(
        ProductFilter filter,
        CancellationToken ct = default)
    {
        return await productReadService.SearchAsync(filter, ct);
    }
}
