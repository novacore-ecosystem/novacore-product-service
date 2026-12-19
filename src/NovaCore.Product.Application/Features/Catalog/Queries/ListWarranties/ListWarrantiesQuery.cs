using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListWarranties;

public sealed record ListWarrantiesQuery(
    bool ActiveOnly) : IQuery<IReadOnlyList<WarrantyDto>>;
