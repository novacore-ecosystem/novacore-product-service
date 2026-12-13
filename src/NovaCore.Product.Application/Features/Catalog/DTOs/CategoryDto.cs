namespace NovaCore.Product.Application.Features.Catalog.DTOs;

public sealed record CategoryDto(
    Guid Id,
    string Name,
    string Description,
    string Slug,
    Guid? ParentId,
    string ImageUrl,
    int SortOrder,
    bool IsActive,
    IReadOnlyDictionary<string, Translation> Translations)
{
    /// <summary>
    /// Maps an entry.
    /// </summary>
    /// <param name="category">Entry</param>
    /// <returns>The DTO</returns>
    public static CategoryDto From(Category category)
        => new(
            category.Id,
            category.Name,
            category.Description,
            category.Slug.Value,
            category.ParentId,
            category.ImageUrl,
            category.SortOrder,
            category.IsActive,
            category.Translations);
}
