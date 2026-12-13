using NovaCore.Product.Domain.Products;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.Application.Abstractions.Persistence;

public interface IProductWriteService
{
    /// <summary>
    /// Saves a new product.
    /// </summary>
    /// <param name="product">Product</param>
    Task AddAsync(
        ProductItem product,
        CancellationToken ct = default);

    /// <summary>
    /// Changes the address and text.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="slug">Slug</param>
    /// <param name="data">Data</param>
    /// <param name="isFeatured">Is featured</param>
    Task UpdateDetailsAsync(
        Guid id,
        Slug slug,
        ProductData data,
        bool isFeatured,
        CancellationToken ct = default);

    /// <summary>
    /// Asks for approval.
    /// </summary>
    /// <param name="id">Product id</param>
    Task SubmitAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Offers the product.
    /// </summary>
    /// <param name="id">Product id</param>
    Task PublishAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Takes the product off the catalog.
    /// </summary>
    /// <param name="id">Product id</param>
    Task HideAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Stops offering the product.
    /// </summary>
    /// <param name="id">Product id</param>
    Task ArchiveAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Brings an archived product back.
    /// </summary>
    /// <param name="id">Product id</param>
    Task RestoreAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Removes the product from every list.
    /// </summary>
    /// <param name="id">Product id</param>
    Task DeleteAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Adds a variant.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="data">Data</param>
    /// <returns>Variant id</returns>
    Task<Guid> AddVariantAsync(
        Guid id,
        VariantData data,
        CancellationToken ct = default);

    /// <summary>
    /// Changes a variant.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="variantId">Variant id</param>
    /// <param name="data">Data</param>
    Task UpdateVariantAsync(
        Guid id,
        Guid variantId,
        VariantData data,
        CancellationToken ct = default);

    /// <summary>
    /// Removes a variant.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="variantId">Variant id</param>
    Task RemoveVariantAsync(
        Guid id,
        Guid variantId,
        CancellationToken ct = default);

    /// <summary>
    /// Chooses the variant shown first.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="variantId">Variant id</param>
    Task SetDefaultVariantAsync(
        Guid id,
        Guid variantId,
        CancellationToken ct = default);

    /// <summary>
    /// Puts the variants in a new order.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="variantIds">Every variant id, in order</param>
    Task ReorderVariantsAsync(
        Guid id,
        IReadOnlyList<Guid> variantIds,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces what a bundle variant consists of.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="variantId">Variant id</param>
    /// <param name="items">Items</param>
    Task SetBundleItemsAsync(
        Guid id,
        Guid variantId,
        IReadOnlyList<BundleItemData> items,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the choices.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="options">Options</param>
    Task SetOptionsAsync(
        Guid id,
        IReadOnlyList<OptionData> options,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the described properties.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="specifications">Specifications</param>
    Task SetSpecificationsAsync(
        Guid id,
        IReadOnlyList<SpecificationData> specifications,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the gallery.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="media">Media</param>
    Task SetMediaAsync(
        Guid id,
        IReadOnlyList<MediaData> media,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the categories.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="categoryIds">Category ids</param>
    Task SetCategoriesAsync(
        Guid id,
        IReadOnlyCollection<Guid> categoryIds,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the tags.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="tagIds">Tag ids</param>
    Task SetTagsAsync(
        Guid id,
        IReadOnlyCollection<Guid> tagIds,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the collections.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="collectionIds">Collection ids</param>
    Task SetCollectionsAsync(
        Guid id,
        IReadOnlyCollection<Guid> collectionIds,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the links to other products.
    /// </summary>
    /// <param name="id">Product id</param>
    /// <param name="relations">Relations</param>
    Task SetRelationsAsync(
        Guid id,
        IReadOnlyList<RelationData> relations,
        CancellationToken ct = default);
}
