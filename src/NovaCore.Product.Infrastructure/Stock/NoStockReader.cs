using NovaCore.Product.Application.Abstractions.Stock;

namespace NovaCore.Product.Infrastructure.Stock;

public sealed class NoStockReader : IStockReader
{
    public Task<IReadOnlyDictionary<Guid, StockLevel>> ReadAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default)
        => Task.FromResult<IReadOnlyDictionary<Guid, StockLevel>>(
            new Dictionary<Guid, StockLevel>());
}
