using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListBrands;

public sealed record ListBrandsQuery(
    bool ActiveOnly) : IQuery<IReadOnlyList<BrandDto>>;
