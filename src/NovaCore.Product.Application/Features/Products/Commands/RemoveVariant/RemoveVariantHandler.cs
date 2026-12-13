using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.RemoveVariant;

public sealed class RemoveVariantHandler(
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher) : ICommandHandler<RemoveVariantCommand>
{
    public async Task Handle(
        RemoveVariantCommand request,
        CancellationToken ct = default)
    {
        await references.EnsureNotInBundleAsync([request.VariantId], ct);

        await productWriteService.RemoveVariantAsync(
            request.ProductId,
            request.VariantId,
            ct);
        await publisher.VariantRemovedAsync(
            request.ProductId,
            request.VariantId,
            ct);
    }
}
