using NovaCore.BuildingBlock.Contract.Products.Events;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Common;

/// <summary>
/// Tells other services what changed, reading the saved product
/// </summary>
public sealed class ProductChangePublisher(
    IProductReadService productReadService,
    IEventOutbox eventOutbox)
{
    /// <summary>
    /// Announces a new product and its variants
    /// </summary>
    /// <param name="productId">Product id</param>
    public async Task CreatedAsync(
        Guid productId,
        CancellationToken ct)
    {
        var product = await ReadAsync(productId, ct);

        var sku = product.Variants
            .OrderByDescending(x => x.IsDefault)
            .Select(x => x.Sku)
            .First();
        var integrationEvent = new ProductCreatedIntegrationEvent(
            product.Id,
            sku,
            product.Name,
            product.Slug.Value);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);

        foreach (var variant in product.Variants)
            await EnqueueCreatedAsync(
                product,
                variant,
                ct);
    }

    /// <summary>
    /// Announces a change of the product itself
    /// </summary>
    /// <param name="productId">Product id</param>
    public async Task UpdatedAsync(
        Guid productId,
        CancellationToken ct)
    {
        var product = await ReadAsync(productId, ct);

        await EnqueueUpdatedAsync(product, ct);
    }

    /// <summary>
    /// Announces a change that variants show too
    /// </summary>
    /// <param name="productId">Product id</param>
    public async Task UpdatedWithVariantsAsync(
        Guid productId,
        CancellationToken ct)
    {
        var product = await ReadAsync(productId, ct);

        await EnqueueUpdatedAsync(product, ct);
        foreach (var variant in product.Variants)
            await EnqueueChangedAsync(
                product,
                variant,
                ct);
    }

    /// <summary>
    /// Announces a new variant
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="variantId">Variant id</param>
    public async Task VariantAddedAsync(
        Guid productId,
        Guid variantId,
        CancellationToken ct)
    {
        var product = await ReadAsync(productId, ct);

        await EnqueueCreatedAsync(
            product,
            product.GetVariant(variantId),
            ct);
        await EnqueueUpdatedAsync(product, ct);
    }

    /// <summary>
    /// Announces a changed variant
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="variantId">Variant id</param>
    public async Task VariantChangedAsync(
        Guid productId,
        Guid variantId,
        CancellationToken ct)
    {
        var product = await ReadAsync(productId, ct);

        await EnqueueChangedAsync(
            product,
            product.GetVariant(variantId),
            ct);
        await EnqueueUpdatedAsync(product, ct);
    }

    /// <summary>
    /// Announces a removed variant
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="variantId">Variant id</param>
    public async Task VariantRemovedAsync(
        Guid productId,
        Guid variantId,
        CancellationToken ct)
    {
        var integrationEvent = new VariantDeletedIntegrationEvent(
            productId,
            variantId);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);

        await UpdatedAsync(productId, ct);
    }

    /// <summary>
    /// Announces a removed product
    /// </summary>
    /// <param name="productId">Product id</param>
    public async Task DeletedAsync(
        Guid productId,
        CancellationToken ct)
    {
        var integrationEvent = new ProductDeletedIntegrationEvent(productId);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);
    }

    /// <summary>
    /// Announces the categories a product joined and left
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="before">Category ids before</param>
    /// <param name="after">Category ids after</param>
    public async Task CategoriesChangedAsync(
        Guid productId,
        IReadOnlyCollection<Guid> before,
        IReadOnlyCollection<Guid> after,
        CancellationToken ct)
    {
        var addedCategoryIds = after.Except(before);
        foreach (var categoryId in addedCategoryIds)
        {
            var assigned = new ProductCategoryAssignedIntegrationEvent(
                productId,
                categoryId);
            await eventOutbox.EnqueueAsync(assigned, ct);
        }

        var removedCategoryIds = before.Except(after);
        foreach (var categoryId in removedCategoryIds)
        {
            var removed = new ProductCategoryRemovedIntegrationEvent(
                productId,
                categoryId);
            await eventOutbox.EnqueueAsync(removed, ct);
        }

        await UpdatedAsync(productId, ct);
    }

    /// <summary>
    /// Announces the tags a product gained and lost
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="before">Tag ids before</param>
    /// <param name="after">Tag ids after</param>
    public async Task TagsChangedAsync(
        Guid productId,
        IReadOnlyCollection<Guid> before,
        IReadOnlyCollection<Guid> after,
        CancellationToken ct)
    {
        var addedTagIds = after.Except(before);
        foreach (var tagId in addedTagIds)
        {
            var assigned = new ProductTagAssignedIntegrationEvent(
                productId,
                tagId);
            await eventOutbox.EnqueueAsync(assigned, ct);
        }

        var removedTagIds = before.Except(after);
        foreach (var tagId in removedTagIds)
        {
            var removed = new ProductTagRemovedIntegrationEvent(
                productId,
                tagId);
            await eventOutbox.EnqueueAsync(removed, ct);
        }

        await UpdatedAsync(productId, ct);
    }

    /// <summary>
    /// Reads the product as it is stored now
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <returns>The product</returns>
    private async Task<ProductItem> ReadAsync(
        Guid productId,
        CancellationToken ct)
    {
        var product = await productReadService.FindAsync(productId, ct)
            ?? throw new NotFoundException(nameof(ProductItem), productId);

        return product;
    }

    /// <summary>
    /// Stores the event of a changed product
    /// </summary>
    /// <param name="product">Product</param>
    private async Task EnqueueUpdatedAsync(
        ProductItem product,
        CancellationToken ct)
    {
        var integrationEvent = new ProductUpdatedIntegrationEvent(
            product.Id,
            product.Name,
            product.Slug.Value);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);
    }

    /// <summary>
    /// Stores the event of a new variant
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="variant">Variant</param>
    private async Task EnqueueCreatedAsync(
        ProductItem product,
        ProductVariant variant,
        CancellationToken ct)
    {
        var integrationEvent = new VariantCreatedIntegrationEvent(
            product.Id,
            variant.Id,
            variant.Sku,
            product.Name,
            variant.Name,
            variant.Price,
            ToStatus(variant))
        {
            ProductKind = product.Kind.ToString(),
            TracksStock = CountsStock(variant),
            Components = ToComponents(variant),
        };
        await eventOutbox.EnqueueAsync(integrationEvent, ct);
    }

    /// <summary>
    /// Stores the event of a changed variant
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="variant">Variant</param>
    private async Task EnqueueChangedAsync(
        ProductItem product,
        ProductVariant variant,
        CancellationToken ct)
    {
        var integrationEvent = new VariantUpdatedIntegrationEvent(
            product.Id,
            variant.Id,
            product.Name,
            variant.Name,
            variant.Sku,
            variant.Price,
            ToStatus(variant))
        {
            ProductKind = product.Kind.ToString(),
            TracksStock = CountsStock(variant),
            Components = ToComponents(variant),
        };
        await eventOutbox.EnqueueAsync(integrationEvent, ct);
    }

    /// <summary>
    /// Says whether the variant is on sale, as events word it
    /// </summary>
    /// <param name="variant">Variant</param>
    /// <returns>Active or Inactive</returns>
    private static string ToStatus(
        ProductVariant variant) => variant.IsActive
            ? "Active"
            : "Inactive";

    /// <summary>
    /// Whether stock is counted for the variant itself
    /// </summary>
    /// <param name="variant">Variant</param>
    /// <returns>True when counted</returns>
    private static bool CountsStock(
        ProductVariant variant) => variant.TracksStock && !variant.IsBundle;

    /// <summary>
    /// Lists what a bundle is made of
    /// </summary>
    /// <param name="variant">Variant</param>
    /// <returns>A collection of parts</returns>
    private static VariantComponent[] ToComponents(ProductVariant variant)
        => [.. variant.BundleItems
            .OrderBy(x => x.SortOrder)
            .Select(x => new VariantComponent(
                x.ComponentVariantId,
                x.Quantity))];
}
