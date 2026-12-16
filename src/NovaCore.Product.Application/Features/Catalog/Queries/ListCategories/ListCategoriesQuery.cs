using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListCategories;

public sealed record ListCategoriesQuery(
    bool ActiveOnly) : IQuery<IReadOnlyList<CategoryDto>>;
