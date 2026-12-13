using NovaCore.Product.Application.Abstractions.Search;

namespace NovaCore.Product.Application.Features.Products.Commands.SyncProductSearch;

public sealed class SyncProductSearchHandler(
    IProductSearchIndex searchIndex) : ICommandHandler<SyncProductSearchCommand>
{
    public async Task Handle(
        SyncProductSearchCommand request,
        CancellationToken ct = default)
    {
        await searchIndex.SyncAsync(request.ProductId, ct);
    }
}
