using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.SetBundleItems;

public sealed class SetBundleItemsHandler(
    IProductReadService productReadService,
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher) : ICommandHandler<SetBundleItemsCommand>
{
    public async Task Handle(
        SetBundleItemsCommand request,
        CancellationToken ct = default)
    {
        if (request.Items.Count > 0)
            await references.EnsureNotInBundleAsync([request.VariantId], ct);

        var componentIds = request.Items
            .Select(x => x.VariantId)
            .ToList();
        var components = await productReadService.ListVariantsAsync(
            componentIds,
            ct);
        if (components.Any(x => x.IsBundle))
            throw new BadRequestException("A bundle cannot contain another bundle.");

        var byId = components.ToDictionary(x => x.Id);
        var items = request.Items
            .Select(x => ToItem(x, byId))
            .ToList();
        await productWriteService.SetBundleItemsAsync(
            request.ProductId,
            request.VariantId,
            items,
            ct);
        await publisher.VariantChangedAsync(
            request.ProductId,
            request.VariantId,
            ct);
    }

    /// <summary>
    /// Completes a line with the product of its variant
    /// </summary>
    /// <param name="line">Line</param>
    /// <param name="components">Variants by id</param>
    /// <returns>The line</returns>
    private static BundleItemData ToItem(
        BundleLineInput line,
        Dictionary<Guid, ProductVariant> components)
    {
        var component = components.GetValueOrDefault(line.VariantId)
            ?? throw new NotFoundException(nameof(ProductVariant), line.VariantId);

        return new BundleItemData(
            component.ProductId,
            component.Id,
            line.Quantity,
            line.Note);
    }
}
