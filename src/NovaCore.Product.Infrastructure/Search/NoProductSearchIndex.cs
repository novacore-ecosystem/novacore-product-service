using NovaCore.Product.Application.Abstractions.Search;

namespace NovaCore.Product.Infrastructure.Search;

public sealed class NoProductSearchIndex : IProductSearchIndex
{
    public Task SyncAsync(
        Guid productId,
        CancellationToken ct = default)
        => Task.CompletedTask;

    public Task<int> RebuildAsync(
        CancellationToken ct = default) => Task.FromResult(0);
}
