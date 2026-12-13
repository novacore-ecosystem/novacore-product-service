using NovaCore.Product.Domain.Products.Enums;

namespace NovaCore.Product.Application.Abstractions.Persistence;

public sealed record ProductFilter(
    string? Text = null,
    ProductKind? Kind = null,
    ProductStatus? Status = null,
    Guid? BrandId = null,
    Guid? CategoryId = null,
    Guid? TagId = null,
    Guid? CollectionId = null,
    bool? IsFeatured = null,
    int Page = 1,
    int PageSize = 20);
