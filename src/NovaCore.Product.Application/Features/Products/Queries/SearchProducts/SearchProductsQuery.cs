using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Products.DTOs;

namespace NovaCore.Product.Application.Features.Products.Queries.SearchProducts;

public sealed record SearchProductsQuery(
    ProductFilter Filter) : IQuery<PaginatedResult<ProductListItemDto>>;
