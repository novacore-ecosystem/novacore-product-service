using NovaCore.Product.Application.Abstractions.Stock;

namespace NovaCore.Product.Application.Features.Products.DTOs;

public sealed record BundleItemDto(
    Guid ComponentProductId,
    Guid ComponentVariantId,
    int Quantity,
    string Note);

public sealed record VariantDto(
    Guid Id,
    string Name,
    string Sku,
    string Barcode,
    string Gtin,
    string Mpn,
    decimal? Price,
    decimal? CompareAtPrice,
    decimal? Cost,
    string Currency,
    bool TracksStock,
    Shipping? Shipping,
    Guid? WarrantyPolicyId,
    bool IsDefault,
    bool IsActive,
    int SortOrder,
    IReadOnlyList<Guid> OptionValueIds,
    IReadOnlyDictionary<string, Translation> Translations,
    IReadOnlyList<BundleItemDto> BundleItems,
    StockDto Stock)
{
    /// <summary>
    /// Maps a variant.
    /// </summary>
    /// <param name="variant">Variant</param>
    /// <param name="levels">Levels by variant id</param>
    /// <returns>The DTO</returns>
    public static VariantDto From(
        ProductVariant variant,
        IReadOnlyDictionary<Guid, StockLevel> levels)
    {
        var items = variant.BundleItems
            .OrderBy(x => x.SortOrder)
            .Select(x => new BundleItemDto(
                x.ComponentProductId,
                x.ComponentVariantId,
                x.Quantity,
                x.Note))
            .ToList();

        return new(
            variant.Id,
            variant.Name,
            variant.Sku,
            variant.Barcode,
            variant.Gtin,
            variant.Mpn,
            variant.Price,
            variant.CompareAtPrice,
            variant.Cost,
            variant.Currency,
            variant.TracksStock,
            variant.Shipping,
            variant.WarrantyPolicyId,
            variant.IsDefault,
            variant.IsActive,
            variant.SortOrder,
            variant.OptionValueIds,
            variant.Translations,
            items,
            StockDto.From(variant, levels));
    }
}

public sealed record MediaDto(
    MediaType Type,
    string Url,
    string ThumbnailUrl,
    string Alt,
    string Title,
    Guid? VariantId,
    bool IsPrimary)
{
    /// <summary>
    /// Maps a gallery entry.
    /// </summary>
    /// <param name="media">Media</param>
    /// <returns>The DTO</returns>
    public static MediaDto From(ProductMedia media)
        => new(
            media.Type,
            media.Url,
            media.ThumbnailUrl,
            media.Alt,
            media.Title,
            media.VariantId,
            media.IsPrimary);
}

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Slug,
    ProductKind Kind,
    ProductStatus Status,
    string Summary,
    string Description,
    Guid? BrandId,
    bool IsFeatured,
    int SortOrder,
    DateTime? PublishedAt,
    string SeoTitle,
    string SeoDescription,
    IReadOnlyDictionary<string, Translation> Translations,
    IReadOnlyList<VariantDto> Variants,
    IReadOnlyList<OptionData> Options,
    IReadOnlyList<SpecificationData> Specifications,
    IReadOnlyList<MediaDto> Media,
    IReadOnlyList<Guid> CategoryIds,
    IReadOnlyList<Guid> TagIds,
    IReadOnlyList<Guid> CollectionIds,
    IReadOnlyList<RelationData> Relations)
{
    /// <summary>
    /// Maps a product with everything it has.
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="levels">Levels by variant id</param>
    /// <returns>The DTO</returns>
    public static ProductDto From(
        ProductItem product,
        IReadOnlyDictionary<Guid, StockLevel> levels)
    {
        var variants = product.Variants
            .OrderBy(x => x.SortOrder)
            .Select(x => VariantDto.From(x, levels))
            .ToList();
        var options = product.Options
            .OrderBy(x => x.SortOrder)
            .Select(x => new OptionData(x.OptionDefinitionId, x.ValueIds))
            .ToList();
        var specifications = product.Specifications
            .OrderBy(x => x.SortOrder)
            .Select(x => new SpecificationData(x.DefinitionId, x.Value))
            .ToList();
        var media = product.Media
            .OrderBy(x => x.SortOrder)
            .Select(MediaDto.From)
            .ToList();
        var categoryIds = product.Categories
            .Select(x => x.CategoryId)
            .ToList();
        var tagIds = product.Tags
            .Select(x => x.TagId)
            .ToList();
        var collectionIds = product.Collections
            .Select(x => x.CollectionId)
            .ToList();
        var relations = product.Relations
            .OrderBy(x => x.Priority)
            .Select(x => new RelationData(x.TargetProductId, x.Type))
            .ToList();

        return new(
            product.Id,
            product.Name,
            product.Slug.Value,
            product.Kind,
            product.Status,
            product.Summary,
            product.Description,
            product.BrandId,
            product.IsFeatured,
            product.SortOrder,
            product.PublishedAt,
            product.SeoTitle,
            product.SeoDescription,
            product.Translations,
            variants,
            options,
            specifications,
            media,
            categoryIds,
            tagIds,
            collectionIds,
            relations);
    }
}
