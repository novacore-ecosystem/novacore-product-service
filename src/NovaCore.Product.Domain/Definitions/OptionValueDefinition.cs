using NovaCore.Product.Domain.Catalog;

namespace NovaCore.Product.Domain.Definitions;

public sealed class OptionValueDefinition : BaseEntity<Guid>, IAuditable
{
    /// <summary>Choice the value belongs to.</summary>
    public Guid OptionDefinitionId { get; private set; }
    /// <summary>Stable key of the value, such as red.</summary>
    public Code Code { get; private set; } = null!;
    /// <summary>Name in the default language.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Position among the values.</summary>
    public int SortOrder { get; private set; }
    /// <summary>Text of other languages.</summary>
    public Dictionary<string, Translation> Translations { get; private set; } = [];

    private OptionValueDefinition()
    {
    }

    /// <summary>
    /// Creates a value of a choice.
    /// </summary>
    /// <param name="optionDefinitionId">Choice id</param>
    /// <param name="code">Code</param>
    /// <param name="name">Name</param>
    /// <param name="sortOrder">Position</param>
    /// <param name="translations">Translations by language</param>
    /// <returns>The value</returns>
    internal static OptionValueDefinition Create(
        Guid optionDefinitionId,
        Code code,
        string name,
        int sortOrder,
        IReadOnlyDictionary<string, Translation>? translations)
    {
        var value = new OptionValueDefinition
        {
            Id = Guid.CreateVersion7(),
            OptionDefinitionId = optionDefinitionId,
            Code = code,
        };
        value.Change(
            name,
            sortOrder,
            translations);

        return value;
    }

    /// <summary>
    /// Changes the labels and position.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="sortOrder">Position</param>
    /// <param name="translations">Translations by language</param>
    internal void Change(
        string name,
        int sortOrder,
        IReadOnlyDictionary<string, Translation>? translations)
    {
        Name = Guard.Required(
            name,
            CatalogEntry.MaxNameLength,
            "Name");
        SortOrder = sortOrder;
        Translations = Common.Translations.Normalize(translations);
    }
}
