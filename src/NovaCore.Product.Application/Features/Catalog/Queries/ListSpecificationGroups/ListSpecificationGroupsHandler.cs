using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListSpecificationGroups;

public sealed class ListSpecificationGroupsHandler(
    ICatalogStore catalogStore) : IQueryHandler<ListSpecificationGroupsQuery, IReadOnlyList<SpecificationGroupDto>>
{
    public async Task<IReadOnlyList<SpecificationGroupDto>> Handle(
        ListSpecificationGroupsQuery request,
        CancellationToken ct = default)
    {
        var entries = await catalogStore.ListAsync<SpecificationGroup>(ct);

        var shown = entries
            .Where(x => x.IsActive || !request.ActiveOnly)
            .Select(SpecificationGroupDto.From)
            .ToList();

        return shown;
    }
}
