namespace NovaCore.Product.Application.Features.Catalog.DTOs;

public sealed record SpecificationGroupDto(
    Guid Id,
    string Name,
    string Description,
    string Code,
    int SortOrder,
    bool IsActive,
    IReadOnlyDictionary<string, Translation> Translations)
{
    /// <summary>
    /// Maps an entry.
    /// </summary>
    /// <param name="group">Entry</param>
    /// <returns>The DTO</returns>
    public static SpecificationGroupDto From(SpecificationGroup group)
        => new(
            group.Id,
            group.Name,
            group.Description,
            group.Code.Value,
            group.SortOrder,
            group.IsActive,
            group.Translations);
}
