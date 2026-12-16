using NovaCore.Product.Domain.Products.Enums;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.Domain.Products;

public sealed class ProductMedia : BaseEntity<Guid>, IAuditable
{
    /// <summary>Longest display text</summary>
    public const int MaxTextLength = 300;

    /// <summary>Product it shows</summary>
    public Guid ProductId { get; private set; }
    /// <summary>Variant it shows, null for the whole product</summary>
    public Guid? VariantId { get; private set; }
    /// <summary>Kind of file</summary>
    public MediaType Type { get; private set; }
    /// <summary>Where the file is</summary>
    public string Url { get; private set; } = string.Empty;
    /// <summary>Small preview</summary>
    public string ThumbnailUrl { get; private set; } = string.Empty;
    /// <summary>Text for screen readers</summary>
    public string Alt { get; private set; } = string.Empty;
    /// <summary>Caption</summary>
    public string Title { get; private set; } = string.Empty;
    /// <summary>Whether it represents the product</summary>
    public bool IsPrimary { get; private set; }
    /// <summary>Order in the gallery</summary>
    public int SortOrder { get; private set; }

    private ProductMedia()
    {
    }

    /// <summary>
    /// Creates a gallery entry
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="data">Data</param>
    /// <param name="isPrimary">Is primary</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The entry</returns>
    internal static ProductMedia Create(
        Guid productId,
        MediaData data,
        bool isPrimary,
        int sortOrder)
    {
        var url = Guard.Url(data.Url, "Url");
        if (url.Length == 0)
            throw ExceptionFactory.RequiredField("Url cannot be empty.");

        return new ProductMedia
        {
            Id = Guid.CreateVersion7(),
            ProductId = productId,
            VariantId = data.VariantId,
            Type = data.Type,
            Url = url,
            ThumbnailUrl = Guard.Url(data.ThumbnailUrl, "ThumbnailUrl"),
            Alt = Guard.Optional(
                data.Alt,
                MaxTextLength,
                "Alt"),
            Title = Guard.Optional(
                data.Title,
                MaxTextLength,
                "Title"),
            IsPrimary = isPrimary,
            SortOrder = sortOrder,
        };
    }
}
