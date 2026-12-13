using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.SetProductTags;

public sealed class SetProductTagsHandler(
    IProductReadService productReadService,
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher) : ICommandHandler<SetProductTagsCommand>
{
    public async Task Handle(
        SetProductTagsCommand request,
        CancellationToken ct = default)
    {
        var product = await productReadService.FindAsync(request.ProductId, ct)
            ?? throw new NotFoundException(nameof(ProductItem), request.ProductId);
        await references.EnsureEntriesAsync<Tag>(request.TagIds, ct);

        var before = product.Tags
            .Select(x => x.TagId)
            .ToList();
        await productWriteService.SetTagsAsync(
            product.Id,
            request.TagIds,
            ct);
        await publisher.TagsChangedAsync(
            product.Id,
            before,
            request.TagIds,
            ct);
    }
}
