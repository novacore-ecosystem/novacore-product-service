namespace NovaCore.Product.Application.Features.Catalog.DTOs;

public sealed record SpecificationDto(
    Guid Id,
    string Name,
    string Description,
    Guid GroupId,
    string Code,
    AttributeDataType DataType,
    string Unit,
    int SortOrder,
    bool IsActive,
    IReadOnlyDictionary<string, Translation> Translations)
{
    /// <summary>
    /// Maps an entry.
    /// </summary>
    /// <param name="specification">Entry</param>
    /// <returns>The DTO</returns>
    public static SpecificationDto From(SpecificationDefinition specification)
        => new(
            specification.Id,
            specification.Name,
            specification.Description,
            specification.GroupId,
            specification.Code.Value,
            specification.DataType,
            specification.Unit,
            specification.SortOrder,
            specification.IsActive,
            specification.Translations);
}
