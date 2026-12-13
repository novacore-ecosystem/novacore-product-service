namespace NovaCore.Product.Domain.Products.Enums;

public enum ShippingClass : byte
{
    /// <summary>Ordinary parcel.</summary>
    Standard = 1,
    /// <summary>Takes much room.</summary>
    Bulky = 2,
    /// <summary>Over the usual size.</summary>
    Oversized = 3,
    /// <summary>Breaks easily.</summary>
    Fragile = 4,
    /// <summary>Dangerous goods.</summary>
    Hazardous = 5,
    /// <summary>Must stay cold.</summary>
    ColdChain = 6,
}
