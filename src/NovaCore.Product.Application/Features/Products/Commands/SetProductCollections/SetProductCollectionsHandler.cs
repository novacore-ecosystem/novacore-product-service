using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.SetProductCollections;

public sealed class SetProductCollectionsHandler(
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher) : ICommandHandler<SetProductCollectionsCommand>
{
    public async Task Handle(
        SetProductCollectionsCommand request,
        CancellationToken ct = default)
    {
        await references.EnsureEntriesAsync<Collection>(
            request.CollectionIds,
            ct);

        await productWriteService.SetCollectionsAsync(
            request.ProductId,
            request.CollectionIds,
            ct);
        await publisher.UpdatedAsync(request.ProductId, ct);
    }
}
