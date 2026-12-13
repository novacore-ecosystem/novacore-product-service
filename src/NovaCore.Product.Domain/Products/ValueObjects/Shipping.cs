using NovaCore.Product.Domain.Products.Enums;

namespace NovaCore.Product.Domain.Products.ValueObjects;

public sealed record Shipping(
    ShippingClass Class,
    decimal? WeightGrams = null,
    decimal? LengthCm = null,
    decimal? WidthCm = null,
    decimal? HeightCm = null,
    bool AllowBackOrder = false);
