namespace NovaCore.Product.Persistence.Contexts.Products;

internal static class ProductIncludes
{
    /// <summary>
    /// Loads everything a product has
    /// </summary>
    /// <param name="query">Query</param>
    /// <returns>The query</returns>
    internal static IQueryable<ProductItem> IncludeAll(
        this IQueryable<ProductItem> query)
        => query
            .Include(x => x.Variants)
                .ThenInclude(x => x.BundleItems)
            .Include(x => x.Options)
            .Include(x => x.Specifications)
            .Include(x => x.Media)
            .Include(x => x.Categories)
            .Include(x => x.Tags)
            .Include(x => x.Collections)
            .Include(x => x.Relations)
            .AsSplitQuery();

    /// <summary>
    /// Loads what a list shows
    /// </summary>
    /// <param name="query">Query</param>
    /// <returns>The query</returns>
    internal static IQueryable<ProductItem> IncludeListed(
        this IQueryable<ProductItem> query)
        => query
            .Include(x => x.Variants)
                .ThenInclude(x => x.BundleItems)
            .Include(x => x.Media)
            .AsSplitQuery();
}
