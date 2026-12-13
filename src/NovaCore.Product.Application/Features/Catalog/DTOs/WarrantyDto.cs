namespace NovaCore.Product.Application.Features.Catalog.DTOs;

public sealed record WarrantyDto(
    Guid Id,
    string Name,
    string Description,
    WarrantyType Type,
    int Duration,
    DurationUnit DurationUnit,
    int SortOrder,
    bool IsActive,
    IReadOnlyDictionary<string, Translation> Translations)
{
    /// <summary>
    /// Maps an entry.
    /// </summary>
    /// <param name="warranty">Entry</param>
    /// <returns>The DTO</returns>
    public static WarrantyDto From(WarrantyPolicy warranty)
        => new(
            warranty.Id,
            warranty.Name,
            warranty.Description,
            warranty.Type,
            warranty.Duration,
            warranty.DurationUnit,
            warranty.SortOrder,
            warranty.IsActive,
            warranty.Translations);
}
