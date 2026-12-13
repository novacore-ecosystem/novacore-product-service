using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListCollections;

public sealed class ListCollectionsHandler(
    ICatalogStore catalogStore) : IQueryHandler<ListCollectionsQuery, IReadOnlyList<CollectionDto>>
{
    public async Task<IReadOnlyList<CollectionDto>> Handle(
        ListCollectionsQuery request,
        CancellationToken ct = default)
    {
        var entries = await catalogStore.ListAsync<Collection>(ct);

        var shown = entries
            .Where(x => x.IsActive || !request.ActiveOnly)
            .Select(CollectionDto.From)
            .ToList();

        return shown;
    }
}
