using System.Globalization;

using NovaCore.Product.Domain.Catalog;
using NovaCore.Product.Domain.Definitions.Enums;

namespace NovaCore.Product.Domain.Definitions;

public sealed class SpecificationDefinition : CatalogEntry
{
    /// <summary>Longest unit</summary>
    public const int MaxUnitLength = 30;

    /// <summary>Group it is listed under</summary>
    public Guid GroupId { get; private set; }
    /// <summary>Stable key of the specification</summary>
    public Code Code { get; private set; } = null!;
    /// <summary>Kind of value it takes</summary>
    public AttributeDataType DataType { get; private set; }
    /// <summary>Unit shown after values</summary>
    public string Unit { get; private set; } = string.Empty;

    private SpecificationDefinition()
    {
    }

    #region Definition

    // What can be said about a product and which values are accepted

    /// <summary>
    /// Creates an active specification
    /// </summary>
    /// <param name="groupId">Group id</param>
    /// <param name="code">Code</param>
    /// <param name="dataType">Data type</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The specification</returns>
    public static SpecificationDefinition Create(
        Guid groupId,
        Code code,
        AttributeDataType dataType,
        string name,
        string? description = null,
        int sortOrder = 0)
    {
        var definition = new SpecificationDefinition
        {
            Id = Guid.CreateVersion7(),
            GroupId = groupId,
            Code = code,
            DataType = dataType,
        };
        definition.Describe(
            name,
            description,
            sortOrder);

        return definition;
    }

    /// <summary>
    /// Changes the group and unit
    /// </summary>
    /// <param name="groupId">Group id</param>
    /// <param name="unit">Unit</param>
    public void Arrange(
        Guid groupId,
        string? unit)
    {
        GroupId = groupId;
        Unit = Guard.Optional(
            unit,
            MaxUnitLength,
            "Unit");
    }

    /// <summary>
    /// Whether a value fits the data type
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>True when accepted</returns>
    public bool Accepts(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        return DataType switch
        {
            AttributeDataType.Number => long.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out _),
            AttributeDataType.Decimal => decimal.TryParse(
                value,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out _),
            AttributeDataType.Boolean => bool.TryParse(value, out _),
            AttributeDataType.Date => DateOnly.TryParseExact(
                value,
                "yyyy-MM-dd",
                out _),
            _ => true,
        };
    }

    #endregion
}
