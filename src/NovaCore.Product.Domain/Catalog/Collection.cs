namespace NovaCore.Product.Domain.Catalog;

public sealed class Collection : CatalogEntry
{
    /// <summary>Address of the collection</summary>
    public CatalogSlug Slug { get; private set; } = null!;
    /// <summary>Banner picture</summary>
    public string BannerUrl { get; private set; } = string.Empty;
    /// <summary>When it starts to show</summary>
    public DateTime? StartAt { get; private set; }
    /// <summary>When it stops showing</summary>
    public DateTime? EndAt { get; private set; }

    private Collection()
    {
    }

    #region Definition

    // Address, banner and the period the collection runs

    /// <summary>
    /// Creates an active collection
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The collection</returns>
    public static Collection Create(
        CatalogSlug slug,
        string name,
        string? description = null,
        int sortOrder = 0)
    {
        var collection = new Collection
        {
            Id = Guid.CreateVersion7(),
            Slug = slug,
        };
        collection.Describe(
            name,
            description,
            sortOrder);

        return collection;
    }

    /// <summary>
    /// Changes how and when the collection is shown
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="bannerUrl">Banner url</param>
    /// <param name="startAt">Start time</param>
    /// <param name="endAt">End time</param>
    public void Present(
        CatalogSlug slug,
        string? bannerUrl,
        DateTime? startAt,
        DateTime? endAt)
    {
        if (startAt > endAt)
            throw ExceptionFactory.InvalidRange("The collection cannot end before it starts.");

        Slug = slug;
        BannerUrl = Guard.Url(bannerUrl, "BannerUrl");
        StartAt = startAt;
        EndAt = endAt;
    }

    #endregion
}
