namespace NovaCore.Product.Application.Common;

public sealed class ProductSettings
{
    /// <summary>Configuration section.</summary>
    public const string Section = "Product";
    /// <summary>Currency of a price given without one.</summary>
    public string DefaultCurrency { get; set; } = "VND";
}
