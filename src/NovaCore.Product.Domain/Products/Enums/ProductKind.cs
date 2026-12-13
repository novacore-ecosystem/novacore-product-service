namespace NovaCore.Product.Domain.Products.Enums;

public enum ProductKind : byte
{
    /// <summary>Goods that can be shipped.</summary>
    Physical = 1,
    /// <summary>Files or licenses.</summary>
    Digital = 2,
    /// <summary>Work done for the buyer.</summary>
    Service = 3,
    /// <summary>Paid again each period.</summary>
    Subscription = 4,
}
