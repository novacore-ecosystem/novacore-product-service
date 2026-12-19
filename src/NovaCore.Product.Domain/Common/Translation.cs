namespace NovaCore.Product.Domain.Common;

public sealed record Translation(
    string Name,
    string Summary = "",
    string Description = "",
    string? SeoTitle = null,
    string? SeoDescription = null);
