using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

using Microsoft.Extensions.Options;

namespace NovaCore.Product.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductHandler(
    IProductReadService productReadService,
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher,
    IOptions<ProductSettings> settings) : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateProductCommand request,
        CancellationToken ct = default)
    {
        var slug = SlugText.Choose(request.Slug, request.Product.Name);
        var isSlugTaken = await productReadService.IsSlugTakenAsync(
            slug,
            ct: ct);
        if (isSlugTaken)
        {
            if (!string.IsNullOrWhiteSpace(request.Slug))
                throw new ConflictException($"The slug '{slug.Value}' is already used.");

            slug = SlugText.Vary(slug);
        }

        var variant = request.Variant ?? ToOnlyVariant(request);
        await references.EnsureBrandAsync(request.Product.BrandId, ct);
        await references.EnsureSkuFreeAsync(
            variant.Sku,
            productId: null,
            ct);
        if (variant.WarrantyPolicyId is not null)
            await references.EnsureEntriesAsync<WarrantyPolicy>(
                [variant.WarrantyPolicyId.Value],
                ct);

        var product = ProductItem.Create(
            slug,
            request.Product,
            variant);
        await productWriteService.AddAsync(product, ct);
        await publisher.CreatedAsync(product.Id, ct);

        return product.Id;
    }

    /// <summary>
    /// Builds the single variant of a product sold one way only
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>The variant</returns>
    private VariantData ToOnlyVariant(CreateProductCommand request)
    {
        var pricing = new Pricing(
            request.Price,
            request.Currency ?? settings.Value.DefaultCurrency);
        var tracksStock = request.TracksStock ?? request.Product.Kind == ProductKind.Physical;

        return new VariantData(
            "Default",
            pricing,
            tracksStock);
    }
}
