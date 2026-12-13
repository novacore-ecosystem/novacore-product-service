namespace NovaCore.Product.Domain.Catalog;

/// <summary>
/// Named entry that products are described or grouped with.
/// </summary>
public abstract class CatalogEntry : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest name.</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest description.</summary>
    public const int MaxDescriptionLength = 2000;

    /// <summary>Name in the default language.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>What the entry stands for.</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Position in lists.</summary>
    public int SortOrder { get; private set; }
    /// <summary>Whether it can be used.</summary>
    public bool IsActive { get; private set; } = true;
    /// <summary>Text of other languages.</summary>
    public Dictionary<string, Translation> Translations { get; private set; } = [];

    #region Labels

    // Text, position and availability shared by every entry.

    /// <summary>
    /// Changes the labels and position.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Position</param>
    public void Describe(
        string name,
        string? description,
        int sortOrder)
    {
        Name = Guard.Required(
            name,
            MaxNameLength,
            "Name");
        Description = Guard.Optional(
            description,
            MaxDescriptionLength,
            "Description");
        SortOrder = sortOrder;
    }

    /// <summary>
    /// Replaces the text of other languages.
    /// </summary>
    /// <param name="translations">Translations by language</param>
    public void Translate(IReadOnlyDictionary<string, Translation>? translations)
        => Translations = Common.Translations.Normalize(translations);

    /// <summary>
    /// Switches the entry on or off.
    /// </summary>
    /// <param name="isActive">Is active</param>
    public void SetActive(bool isActive) => IsActive = isActive;

    #endregion
}
