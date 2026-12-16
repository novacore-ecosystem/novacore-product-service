using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListCollections;

public sealed record ListCollectionsQuery(
    bool ActiveOnly) : IQuery<IReadOnlyList<CollectionDto>>;
