using NovaCore.Product.Domain.Products;

namespace NovaCore.Product.Infrastructure.Search;

public sealed record ProductSearchDocument(
    string Id,
    string Name,
    string Summary,
    string Description,
    string Translated,
    IReadOnlyList<string> Skus,
    string Kind,
    string Status,
    string? BrandId,
    IReadOnlyList<string> CategoryIds,
    IReadOnlyList<string> TagIds,
    IReadOnlyList<string> CollectionIds,
    bool IsFeatured,
    int SortOrder)
{
    /// <summary>
    /// Copies what a product is searched by.
    /// </summary>
    /// <param name="product">Product</param>
    /// <returns>The document</returns>
    public static ProductSearchDocument From(ProductItem product)
    {
        var translated = product.Translations.Values
            .Select(x => $"{x.Name} {x.Summary}");
        var skus = product.Variants
            .Select(x => x.Sku)
            .ToList();
        var categoryIds = product.Categories
            .Select(x => x.CategoryId.ToString())
            .ToList();
        var tagIds = product.Tags
            .Select(x => x.TagId.ToString())
            .ToList();
        var collectionIds = product.Collections
            .Select(x => x.CollectionId.ToString())
            .ToList();

        return new(
            product.Id.ToString(),
            product.Name,
            product.Summary,
            product.Description,
            string.Join(' ', translated),
            skus,
            product.Kind.ToString(),
            product.Status.ToString(),
            product.BrandId?.ToString(),
            categoryIds,
            tagIds,
            collectionIds,
            product.IsFeatured,
            product.SortOrder);
    }
}
