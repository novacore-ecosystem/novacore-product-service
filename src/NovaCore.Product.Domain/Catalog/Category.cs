namespace NovaCore.Product.Domain.Catalog;

public sealed class Category : CatalogEntry
{
    /// <summary>Address of the category</summary>
    public CatalogSlug Slug { get; private set; } = null!;
    /// <summary>Category above, null at the top</summary>
    public Guid? ParentId { get; private set; }
    /// <summary>Picture of the category</summary>
    public string ImageUrl { get; private set; } = string.Empty;

    private Category()
    {
    }

    #region Definition

    // Address, place in the tree and picture

    /// <summary>
    /// Creates an active category
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The category</returns>
    public static Category Create(
        CatalogSlug slug,
        string name,
        string? description = null,
        int sortOrder = 0)
    {
        var category = new Category
        {
            Id = Guid.CreateVersion7(),
            Slug = slug,
        };
        category.Describe(
            name,
            description,
            sortOrder);

        return category;
    }

    /// <summary>
    /// Changes the address and picture
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="imageUrl">Image url</param>
    public void Present(
        CatalogSlug slug,
        string? imageUrl)
    {
        Slug = slug;
        ImageUrl = Guard.Url(imageUrl, "ImageUrl");
    }

    /// <summary>
    /// Puts the category under another one
    /// </summary>
    /// <param name="parentId">Category above</param>
    public void MoveTo(Guid? parentId)
    {
        if (parentId == Id)
            throw ExceptionFactory.InvalidState("A category cannot be its own parent.");

        ParentId = parentId;
    }

    #endregion
}
