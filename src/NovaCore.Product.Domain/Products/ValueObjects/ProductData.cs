using NovaCore.Product.Domain.Products.Enums;

namespace NovaCore.Product.Domain.Products.ValueObjects;

public sealed record ProductData(
    string Name,
    ProductKind Kind,
    string? Summary = null,
    string? Description = null,
    Guid? BrandId = null,
    int SortOrder = 0,
    string? SeoTitle = null,
    string? SeoDescription = null,
    IReadOnlyDictionary<string, Translation>? Translations = null);
