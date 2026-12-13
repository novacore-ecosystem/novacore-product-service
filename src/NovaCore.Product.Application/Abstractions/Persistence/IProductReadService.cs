using NovaCore.Product.Domain.Products;

namespace NovaCore.Product.Application.Abstractions.Persistence;

public interface IProductReadService
{
    /// <summary>
    /// Reads a product with everything it has.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <returns>The product, or null</returns>
    Task<ProductItem?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads a product by its address.
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <returns>The product, or null</returns>
    Task<ProductItem?> FindBySlugAsync(
        Slug slug,
        CancellationToken ct = default);

    /// <summary>
    /// Lists products with their variants and pictures.
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <returns>One page of products</returns>
    Task<PaginatedResult<ProductItem>> SearchAsync(
        ProductFilter filter,
        CancellationToken ct = default);

    /// <summary>
    /// Lists products with their variants and pictures, in the order of the ids.
    /// </summary>
    /// <param name="ids">Product ids</param>
    /// <returns>A collection of products</returns>
    Task<IReadOnlyList<ProductItem>> ListByIdsAsync(
        IReadOnlyList<Guid> ids,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the ids of every product, a page at a time.
    /// </summary>
    /// <param name="afterId">Last id of the previous page</param>
    /// <param name="limit">Page size</param>
    /// <returns>A collection of ids</returns>
    Task<IReadOnlyList<Guid>> ListIdsAsync(
        Guid? afterId,
        int limit,
        CancellationToken ct = default);

    /// <summary>
    /// Whether another product uses the address.
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="exceptProductId">Product allowed to use it</param>
    /// <returns>True when taken</returns>
    Task<bool> IsSlugTakenAsync(
        Slug slug,
        Guid? exceptProductId = null,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the SKUs that other products already use.
    /// </summary>
    /// <param name="skus">SKUs</param>
    /// <param name="exceptProductId">Product allowed to use them</param>
    /// <returns>A collection of taken SKUs</returns>
    Task<IReadOnlyList<string>> ListTakenSkusAsync(
        IReadOnlyCollection<string> skus,
        Guid? exceptProductId = null,
        CancellationToken ct = default);

    /// <summary>
    /// Lists variants with what they consist of.
    /// </summary>
    /// <param name="variantIds">Variant ids</param>
    /// <returns>A collection of variants of products still there</returns>
    Task<IReadOnlyList<ProductVariant>> ListVariantsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default);

    /// <summary>
    /// Whether a bundle of another product contains one of the variants.
    /// </summary>
    /// <param name="variantIds">Variant ids</param>
    /// <returns>True when contained</returns>
    Task<bool> IsInBundleAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default);
}
