namespace NovaCore.Product.Domain.Catalog;

public sealed class Tag : CatalogEntry
{
    /// <summary>Longest color value</summary>
    public const int MaxColorLength = 20;

    /// <summary>Address of the tag</summary>
    public CatalogSlug Slug { get; private set; } = null!;
    /// <summary>Color of the label</summary>
    public string Color { get; private set; } = string.Empty;

    private Tag()
    {
    }

    #region Definition

    // Address and look of the tag

    /// <summary>
    /// Creates an active tag
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The tag</returns>
    public static Tag Create(
        CatalogSlug slug,
        string name,
        string? description = null,
        int sortOrder = 0)
    {
        var tag = new Tag
        {
            Id = Guid.CreateVersion7(),
            Slug = slug,
        };
        tag.Describe(
            name,
            description,
            sortOrder);

        return tag;
    }

    /// <summary>
    /// Changes how the tag is shown
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="color">Color</param>
    public void Present(
        CatalogSlug slug,
        string? color)
    {
        Slug = slug;
        Color = Guard.Optional(
            color,
            MaxColorLength,
            "Color");
    }

    #endregion
}
