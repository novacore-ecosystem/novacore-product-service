using NovaCore.Product.Domain.Catalog;

namespace NovaCore.Product.Domain.Definitions;

public sealed class OptionDefinition : CatalogEntry
{
    /// <summary>Stable key of the choice, such as color.</summary>
    public Code Code { get; private set; } = null!;
    /// <summary>Values that can be chosen.</summary>
    public ICollection<OptionValueDefinition> Values { get; private set; } = [];

    private OptionDefinition()
    {
    }

    #region Definition

    // The choice and the values it offers.

    /// <summary>
    /// Creates a choice without values.
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The choice</returns>
    public static OptionDefinition Create(
        Code code,
        string name,
        string? description = null,
        int sortOrder = 0)
    {
        var definition = new OptionDefinition
        {
            Id = Guid.CreateVersion7(),
            Code = code,
        };
        definition.Describe(
            name,
            description,
            sortOrder);

        return definition;
    }

    /// <summary>
    /// Adds a value.
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="name">Name</param>
    /// <param name="sortOrder">Position</param>
    /// <param name="translations">Translations by language</param>
    /// <returns>The value</returns>
    public OptionValueDefinition AddValue(
        Code code,
        string name,
        int sortOrder,
        IReadOnlyDictionary<string, Translation>? translations = null)
    {
        if (Values.Any(x => x.Code == code))
            throw ExceptionFactory.Duplicate($"The value '{code.Value}' already exists.");

        var value = OptionValueDefinition.Create(
            Id,
            code,
            name,
            sortOrder,
            translations);
        Values.Add(value);

        return value;
    }

    /// <summary>
    /// Changes the labels of a value.
    /// </summary>
    /// <param name="valueId">Value id</param>
    /// <param name="name">Name</param>
    /// <param name="sortOrder">Position</param>
    /// <param name="translations">Translations by language</param>
    public void ChangeValue(
        Guid valueId,
        string name,
        int sortOrder,
        IReadOnlyDictionary<string, Translation>? translations = null)
        => GetValue(valueId).Change(
            name,
            sortOrder,
            translations);

    /// <summary>
    /// Removes a value.
    /// </summary>
    /// <param name="valueId">Value id</param>
    public void RemoveValue(Guid valueId) => Values.Remove(GetValue(valueId));

    #endregion

    /// <summary>
    /// Reads a value.
    /// </summary>
    /// <param name="valueId">Value id</param>
    /// <returns>The value</returns>
    private OptionValueDefinition GetValue(Guid valueId)
        => Values.FirstOrDefault(x => x.Id == valueId)
            ?? throw ExceptionFactory.EntityNotFound<OptionValueDefinition>(valueId);
}
