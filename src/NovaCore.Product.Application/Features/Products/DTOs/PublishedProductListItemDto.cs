using NovaCore.Product.Application.Features.Products.Common;

namespace NovaCore.Product.Application.Features.Products.DTOs;

public sealed record PublishedProductListItemDto(
    Guid Id,
    string Name,
    string Slug,
    ProductKind Kind,
    string Summary,
    bool IsFeatured,
    PriceSummary Pricing)
{
    /// <summary>
    /// Maps a product for the storefront list.
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="language">Language code</param>
    /// <returns>The DTO</returns>
    public static PublishedProductListItemDto From(
        ProductItem product,
        string? language)
        => new(
            product.Id,
            Localized.Text(
                product.Translations,
                language,
                product.Name,
                x => x.Name),
            product.Slug.Value,
            product.Kind,
            Localized.Text(
                product.Translations,
                language,
                product.Summary,
                x => x.Summary),
            product.IsFeatured,
            PriceSummary.From(product));
}
