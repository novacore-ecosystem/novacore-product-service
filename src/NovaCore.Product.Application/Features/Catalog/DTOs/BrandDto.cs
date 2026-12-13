namespace NovaCore.Product.Application.Features.Catalog.DTOs;

public sealed record BrandDto(
    Guid Id,
    string Name,
    string Description,
    string Slug,
    string LogoUrl,
    string Website,
    string Country,
    bool IsFeatured,
    int SortOrder,
    bool IsActive,
    IReadOnlyDictionary<string, Translation> Translations)
{
    /// <summary>
    /// Maps an entry.
    /// </summary>
    /// <param name="brand">Entry</param>
    /// <returns>The DTO</returns>
    public static BrandDto From(Brand brand)
        => new(
            brand.Id,
            brand.Name,
            brand.Description,
            brand.Slug.Value,
            brand.LogoUrl,
            brand.Website,
            brand.Country,
            brand.IsFeatured,
            brand.SortOrder,
            brand.IsActive,
            brand.Translations);
}
