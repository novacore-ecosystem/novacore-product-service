using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.UpdateVariant;

public sealed class UpdateVariantHandler(
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher) : ICommandHandler<UpdateVariantCommand>
{
    public async Task Handle(
        UpdateVariantCommand request,
        CancellationToken ct = default)
    {
        await references.EnsureSkuFreeAsync(
            request.Variant.Sku,
            request.ProductId,
            ct);
        if (request.Variant.WarrantyPolicyId is not null)
            await references.EnsureEntriesAsync<WarrantyPolicy>(
                [request.Variant.WarrantyPolicyId.Value],
                ct);

        await productWriteService.UpdateVariantAsync(
            request.ProductId,
            request.VariantId,
            request.Variant,
            ct);
        await publisher.VariantChangedAsync(
            request.ProductId,
            request.VariantId,
            ct);
    }
}
