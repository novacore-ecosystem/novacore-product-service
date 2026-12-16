using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.Domain.Products;

public sealed class ProductVariant : BaseEntity<Guid>, IAuditable
{
    /// <summary>Longest name</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest identifier</summary>
    public const int MaxIdentifierLength = 100;
    /// <summary>Length of a currency code</summary>
    public const int CurrencyLength = 3;
    /// <summary>Longest note of a bundle item</summary>
    public const int MaxNoteLength = 500;

    /// <summary>Product it is a variant of</summary>
    public Guid ProductId { get; private set; }
    /// <summary>Name told apart from other variants</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Stock keeping unit</summary>
    public string Sku { get; private set; } = string.Empty;
    /// <summary>Barcode on the package</summary>
    public string Barcode { get; private set; } = string.Empty;
    /// <summary>Global trade item number</summary>
    public string Gtin { get; private set; } = string.Empty;
    /// <summary>Part number of the maker</summary>
    public string Mpn { get; private set; } = string.Empty;
    /// <summary>Selling price, null when the buyer has to ask</summary>
    public decimal? Price { get; private set; }
    /// <summary>Price shown crossed out</summary>
    public decimal? CompareAtPrice { get; private set; }
    /// <summary>What it costs the seller</summary>
    public decimal? Cost { get; private set; }
    /// <summary>Currency of the prices</summary>
    public string Currency { get; private set; } = string.Empty;
    /// <summary>Whether quantities are counted</summary>
    public bool TracksStock { get; private set; }
    /// <summary>How it is delivered, null when nothing is shipped</summary>
    public Shipping? Shipping { get; private set; }
    /// <summary>Warranty that comes with it</summary>
    public Guid? WarrantyPolicyId { get; private set; }
    /// <summary>Whether it is chosen first</summary>
    public bool IsDefault { get; private set; }
    /// <summary>Whether it can be bought</summary>
    public bool IsActive { get; private set; }
    /// <summary>Position among variants</summary>
    public int SortOrder { get; private set; }
    /// <summary>Option values that make up this variant</summary>
    public List<Guid> OptionValueIds { get; private set; } = [];
    /// <summary>Text of other languages</summary>
    public Dictionary<string, Translation> Translations { get; private set; } = [];
    /// <summary>What a bundle consists of</summary>
    public ICollection<ProductBundleItem> BundleItems { get; private set; } = [];
    /// <summary>Whether it is made of other variants</summary>
    public bool IsBundle => BundleItems.Count > 0;

    private ProductVariant()
    {
    }

    #region Definition

    // Identity, price, delivery and the choices a variant stands for

    /// <summary>
    /// Creates a variant of a product
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="data">Data</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The variant</returns>
    internal static ProductVariant Create(
        Guid productId,
        VariantData data,
        int sortOrder)
    {
        var variant = new ProductVariant
        {
            Id = Guid.CreateVersion7(),
            ProductId = productId,
            SortOrder = sortOrder,
        };
        variant.Change(data);

        return variant;
    }

    /// <summary>
    /// Replaces the details
    /// </summary>
    /// <param name="data">Data</param>
    internal void Change(VariantData data)
    {
        Name = Guard.Required(
            data.Name,
            MaxNameLength,
            "Name");
        Sku = Identifier(data.Sku, "Sku").ToUpperInvariant();
        if (Sku.Length == 0)
            Sku = GenerateSku();
        Barcode = Identifier(data.Barcode, "Barcode");
        Gtin = Identifier(data.Gtin, "Gtin");
        Mpn = Identifier(data.Mpn, "Mpn");
        TracksStock = data.TracksStock;
        Shipping = data.Shipping;
        WarrantyPolicyId = data.WarrantyPolicyId;
        OptionValueIds = [.. (data.OptionValueIds ?? []).Distinct()];
        IsActive = data.IsActive;
        Translations = Common.Translations.Normalize(data.Translations);
        ChangePricing(data.Pricing);
    }

    /// <summary>
    /// Replaces the prices
    /// </summary>
    /// <param name="pricing">Pricing</param>
    internal void ChangePricing(Pricing pricing)
    {
        var hasNegativeAmount = pricing.Price < 0
            || pricing.CompareAtPrice < 0
            || pricing.Cost < 0;
        if (hasNegativeAmount)
            throw ExceptionFactory.InvalidRange("Prices cannot be negative.");

        var currency = (pricing.Currency ?? string.Empty)
            .Trim()
            .ToUpperInvariant();
        if (currency.Length != CurrencyLength)
            throw ExceptionFactory.InvalidFormat("Currency must be a three letter code.");

        Price = pricing.Price;
        CompareAtPrice = pricing.CompareAtPrice;
        Cost = pricing.Cost;
        Currency = currency;
    }

    /// <summary>
    /// Sets whether this variant is shown first
    /// </summary>
    /// <param name="isDefault">Is default</param>
    internal void MarkDefault(bool isDefault) => IsDefault = isDefault;

    /// <summary>
    /// Changes the position in the list
    /// </summary>
    /// <param name="sortOrder">Sort order</param>
    internal void MoveTo(int sortOrder) => SortOrder = sortOrder;

    /// <summary>
    /// Lets go of what the variant of a removed product points to
    /// </summary>
    internal void Detach()
    {
        WarrantyPolicyId = null;
        BundleItems.Clear();
    }

    #endregion

    #region Bundle

    // A bundle sells several variants of goods or services as one

    /// <summary>
    /// Replaces what the bundle consists of, in the given order
    /// </summary>
    /// <param name="items">Items</param>
    internal void SetBundleItems(IReadOnlyList<BundleItemData> items)
    {
        if (items.Any(x => x.ComponentVariantId == Id))
            throw ExceptionFactory.InvalidState("A bundle cannot contain itself.");
        if (items.Any(x => x.Quantity <= 0))
            throw ExceptionFactory.InvalidRange("Quantities must be at least one.");
        if (items.DistinctBy(x => x.ComponentVariantId).Count() != items.Count)
            throw ExceptionFactory.Duplicate("A variant is listed twice; raise its quantity instead.");

        BundleItems.Clear();
        for (var i = 0; i < items.Count; i++)
        {
            var note = Guard.Optional(
                items[i].Note,
                MaxNoteLength,
                "Note");
            var item = ProductBundleItem.Create(
                Id,
                items[i],
                note,
                i);
            BundleItems.Add(item);
        }
    }

    #endregion

    /// <summary>
    /// Cleans an optional identifier
    /// </summary>
    /// <param name="value">Value</param>
    /// <param name="name">Name</param>
    /// <returns>The trimmed value</returns>
    private static string Identifier(
        string? value,
        string name)
        => Guard.Optional(
            value,
            MaxIdentifierLength,
            name);

    /// <summary>
    /// Makes a code for a variant given none
    /// </summary>
    /// <returns>The code</returns>
    private static string GenerateSku() => $"SKU-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}";
}
