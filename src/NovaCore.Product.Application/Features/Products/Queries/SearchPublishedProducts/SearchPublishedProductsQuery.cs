using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Products.DTOs;

namespace NovaCore.Product.Application.Features.Products.Queries.SearchPublishedProducts;

public sealed record SearchPublishedProductsQuery(
    ProductFilter Filter,
    string? Language) : IQuery<PaginatedResult<PublishedProductListItemDto>>;
