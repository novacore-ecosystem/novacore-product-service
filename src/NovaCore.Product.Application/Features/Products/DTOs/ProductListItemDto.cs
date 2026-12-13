namespace NovaCore.Product.Application.Features.Products.DTOs;

public sealed record ProductListItemDto(
    Guid Id,
    string Name,
    string Slug,
    ProductKind Kind,
    ProductStatus Status,
    bool IsFeatured,
    int VariantCount,
    PriceSummary Pricing)
{
    /// <summary>
    /// Maps a product for the management list.
    /// </summary>
    /// <param name="product">Product</param>
    /// <returns>The DTO</returns>
    public static ProductListItemDto From(ProductItem product)
        => new(
            product.Id,
            product.Name,
            product.Slug.Value,
            product.Kind,
            product.Status,
            product.IsFeatured,
            product.Variants.Count,
            PriceSummary.From(product));
}
