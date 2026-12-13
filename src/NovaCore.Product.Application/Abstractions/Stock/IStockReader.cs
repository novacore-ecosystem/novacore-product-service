namespace NovaCore.Product.Application.Abstractions.Stock;

public sealed record StockLevel(
    int Quantity,
    bool IsTracked);

public interface IStockReader
{
    /// <summary>
    /// Reads what is available per variant.
    /// </summary>
    /// <param name="variantIds">Variant ids</param>
    /// <returns>Levels by variant id; empty when stock cannot be read</returns>
    Task<IReadOnlyDictionary<Guid, StockLevel>> ReadAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default);
}
