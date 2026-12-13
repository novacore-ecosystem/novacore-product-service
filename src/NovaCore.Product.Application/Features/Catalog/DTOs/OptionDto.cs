namespace NovaCore.Product.Application.Features.Catalog.DTOs;

public sealed record OptionValueDto(
    Guid Id,
    string Code,
    string Name,
    int SortOrder,
    IReadOnlyDictionary<string, Translation> Translations)
{
    /// <summary>
    /// Maps a value.
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>The DTO</returns>
    public static OptionValueDto From(OptionValueDefinition value)
        => new(
            value.Id,
            value.Code.Value,
            value.Name,
            value.SortOrder,
            value.Translations);
}

public sealed record OptionDto(
    Guid Id,
    string Name,
    string Description,
    string Code,
    IReadOnlyList<OptionValueDto> Values,
    int SortOrder,
    bool IsActive,
    IReadOnlyDictionary<string, Translation> Translations)
{
    /// <summary>
    /// Maps a choice with its values.
    /// </summary>
    /// <param name="option">Choice</param>
    /// <returns>The DTO</returns>
    public static OptionDto From(OptionDefinition option)
    {
        var values = option.Values
            .OrderBy(x => x.SortOrder)
            .Select(OptionValueDto.From)
            .ToList();

        return new(
            option.Id,
            option.Name,
            option.Description,
            option.Code.Value,
            values,
            option.SortOrder,
            option.IsActive,
            option.Translations);
    }
}
