namespace NovaCore.Product.Domain.ValueObjects;

public sealed record Translation(
    string Name,
    string Summary = "",
    string Description = "",
    string? SeoTitle = null,
    string? SeoDescription = null);
