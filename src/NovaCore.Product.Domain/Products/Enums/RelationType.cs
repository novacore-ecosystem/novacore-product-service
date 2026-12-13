namespace NovaCore.Product.Domain.Products.Enums;

public enum RelationType : byte
{
    /// <summary>Similar offer.</summary>
    Related = 1,
    /// <summary>Goes with it.</summary>
    Accessory = 2,
    /// <summary>Can be chosen instead.</summary>
    Alternative = 3,
    /// <summary>Takes over from it.</summary>
    Replacement = 4,
    /// <summary>Offered alongside.</summary>
    CrossSell = 5,
    /// <summary>A better version.</summary>
    Upsell = 6,
    /// <summary>Often bought with it.</summary>
    FrequentlyBoughtTogether = 7,
}
