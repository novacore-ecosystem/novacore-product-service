namespace NovaCore.Product.Domain.Products.ValueObjects;

public sealed record VariantData(
    string Name,
    Pricing Pricing,
    bool TracksStock,
    string? Sku = null,
    string? Barcode = null,
    string? Gtin = null,
    string? Mpn = null,
    Shipping? Shipping = null,
    Guid? WarrantyPolicyId = null,
    IReadOnlyList<Guid>? OptionValueIds = null,
    bool IsActive = true,
    IReadOnlyDictionary<string, Translation>? Translations = null);
