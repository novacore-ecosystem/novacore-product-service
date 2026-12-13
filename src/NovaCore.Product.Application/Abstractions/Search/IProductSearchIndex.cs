namespace NovaCore.Product.Application.Abstractions.Search;

public interface IProductSearchIndex
{
    /// <summary>
    /// Brings the entry of a product up to date; removes it when the product is gone.
    /// </summary>
    /// <param name="productId">Product id</param>
    Task SyncAsync(
        Guid productId,
        CancellationToken ct = default);

    /// <summary>
    /// Writes the index again from every product.
    /// </summary>
    /// <returns>Number of products written</returns>
    Task<int> RebuildAsync(CancellationToken ct = default);
}
