namespace NovaCore.Product.Domain.Products.ValueObjects;

/// <summary>
/// What a variant costs.
/// </summary>
/// <remarks>
/// No price means the buyer has to ask; zero means free.
/// </remarks>
public sealed record Pricing(
    decimal? Price,
    string Currency,
    decimal? CompareAtPrice = null,
    decimal? Cost = null);
