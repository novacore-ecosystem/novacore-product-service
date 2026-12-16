using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListSpecificationGroups;

public sealed record ListSpecificationGroupsQuery(
    bool ActiveOnly) : IQuery<IReadOnlyList<SpecificationGroupDto>>;
