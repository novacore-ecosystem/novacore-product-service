using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListSpecifications;

public sealed class ListSpecificationsHandler(
    ICatalogStore catalogStore) : IQueryHandler<ListSpecificationsQuery, IReadOnlyList<SpecificationDto>>
{
    public async Task<IReadOnlyList<SpecificationDto>> Handle(
        ListSpecificationsQuery request,
        CancellationToken ct = default)
    {
        var entries = await catalogStore.ListAsync<SpecificationDefinition>(ct);

        var shown = entries
            .Where(x => x.IsActive || !request.ActiveOnly)
            .Select(SpecificationDto.From)
            .ToList();

        return shown;
    }
}
