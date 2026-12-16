using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.AddVariant;

public sealed class AddVariantHandler(
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher) : ICommandHandler<AddVariantCommand, Guid>
{
    public async Task<Guid> Handle(
        AddVariantCommand request,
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

        var variantId = await productWriteService.AddVariantAsync(
            request.ProductId,
            request.Variant,
            ct);
        await publisher.VariantAddedAsync(
            request.ProductId,
            variantId,
            ct);

        return variantId;
    }
}
