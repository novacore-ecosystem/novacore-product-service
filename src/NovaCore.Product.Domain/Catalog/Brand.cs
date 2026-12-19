namespace NovaCore.Product.Domain.Catalog;

public sealed class Brand : CatalogEntry
{
    /// <summary>Longest country name</summary>
    public const int MaxCountryLength = 100;

    /// <summary>Address of the brand</summary>
    public CatalogSlug Slug { get; private set; } = null!;
    /// <summary>Logo picture</summary>
    public string LogoUrl { get; private set; } = string.Empty;
    /// <summary>Home page of the brand</summary>
    public string Website { get; private set; } = string.Empty;
    /// <summary>Country of origin</summary>
    public string Country { get; private set; } = string.Empty;
    /// <summary>Whether it is highlighted</summary>
    public bool IsFeatured { get; private set; }

    private Brand()
    {
    }

    #region Definition

    // Identity and presentation of the brand

    /// <summary>
    /// Creates an active brand
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The brand</returns>
    public static Brand Create(
        CatalogSlug slug,
        string name,
        string? description = null,
        int sortOrder = 0)
    {
        var brand = new Brand
        {
            Id = Guid.CreateVersion7(),
            Slug = slug,
        };
        brand.Describe(
            name,
            description,
            sortOrder);

        return brand;
    }

    /// <summary>
    /// Changes how the brand is shown
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="logoUrl">Logo url</param>
    /// <param name="website">Website</param>
    /// <param name="country">Country</param>
    /// <param name="isFeatured">Is featured</param>
    public void Present(
        CatalogSlug slug,
        string? logoUrl,
        string? website,
        string? country,
        bool isFeatured)
    {
        Slug = slug;
        LogoUrl = Guard.Url(logoUrl, "LogoUrl");
        Website = Guard.Url(website, "Website");
        Country = Guard.Optional(
            country,
            MaxCountryLength,
            "Country");
        IsFeatured = isFeatured;
    }

    #endregion
}
