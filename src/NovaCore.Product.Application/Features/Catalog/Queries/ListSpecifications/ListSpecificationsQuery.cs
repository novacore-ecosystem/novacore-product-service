using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListSpecifications;

public sealed record ListSpecificationsQuery(
    bool ActiveOnly) : IQuery<IReadOnlyList<SpecificationDto>>;
