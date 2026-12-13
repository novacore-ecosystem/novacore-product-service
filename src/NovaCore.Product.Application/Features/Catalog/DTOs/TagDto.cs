namespace NovaCore.Product.Application.Features.Catalog.DTOs;

public sealed record TagDto(
    Guid Id,
    string Name,
    string Description,
    string Slug,
    string Color,
    int SortOrder,
    bool IsActive,
    IReadOnlyDictionary<string, Translation> Translations)
{
    /// <summary>
    /// Maps an entry.
    /// </summary>
    /// <param name="tag">Entry</param>
    /// <returns>The DTO</returns>
    public static TagDto From(Tag tag)
        => new(
            tag.Id,
            tag.Name,
            tag.Description,
            tag.Slug.Value,
            tag.Color,
            tag.SortOrder,
            tag.IsActive,
            tag.Translations);
}
