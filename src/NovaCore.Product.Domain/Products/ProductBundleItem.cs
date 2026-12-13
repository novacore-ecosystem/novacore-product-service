using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.Domain.Products;

public sealed class ProductBundleItem : BaseEntity<Guid>, IAuditable
{
    /// <summary>Variant that is the bundle.</summary>
    public Guid VariantId { get; private set; }
    /// <summary>Product of the part.</summary>
    public Guid ComponentProductId { get; private set; }
    /// <summary>Variant of the part.</summary>
    public Guid ComponentVariantId { get; private set; }
    /// <summary>How many of the part.</summary>
    public int Quantity { get; private set; }
    /// <summary>What the part is for, such as a step.</summary>
    public string Note { get; private set; } = string.Empty;
    /// <summary>Order of the parts.</summary>
    public int SortOrder { get; private set; }

    private ProductBundleItem()
    {
    }

    /// <summary>
    /// Creates a part of a bundle.
    /// </summary>
    /// <param name="variantId">Bundle variant id</param>
    /// <param name="data">Data</param>
    /// <param name="note">Note</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The part</returns>
    internal static ProductBundleItem Create(
        Guid variantId,
        BundleItemData data,
        string note,
        int sortOrder)
        => new()
        {
            Id = Guid.CreateVersion7(),
            VariantId = variantId,
            ComponentProductId = data.ComponentProductId,
            ComponentVariantId = data.ComponentVariantId,
            Quantity = data.Quantity,
            Note = note,
            SortOrder = sortOrder,
        };
}
