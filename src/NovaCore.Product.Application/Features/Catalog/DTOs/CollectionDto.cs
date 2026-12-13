namespace NovaCore.Product.Application.Features.Catalog.DTOs;

public sealed record CollectionDto(
    Guid Id,
    string Name,
    string Description,
    string Slug,
    string BannerUrl,
    DateTime? StartAt,
    DateTime? EndAt,
    int SortOrder,
    bool IsActive,
    IReadOnlyDictionary<string, Translation> Translations)
{
    /// <summary>
    /// Maps an entry.
    /// </summary>
    /// <param name="collection">Entry</param>
    /// <returns>The DTO</returns>
    public static CollectionDto From(Collection collection)
        => new(
            collection.Id,
            collection.Name,
            collection.Description,
            collection.Slug.Value,
            collection.BannerUrl,
            collection.StartAt,
            collection.EndAt,
            collection.SortOrder,
            collection.IsActive,
            collection.Translations);
}
