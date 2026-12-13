using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Abstractions.Search;

public interface IProductSearch
{
    /// <summary>
    /// Finds a page of products.
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <returns>A page of products</returns>
    Task<PaginatedResult<ProductItem>> SearchAsync(
        ProductFilter filter,
        CancellationToken ct = default);
}
