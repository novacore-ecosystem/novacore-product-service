using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListOptions;

public sealed class ListOptionsHandler(
    ICatalogStore catalogStore) : IQueryHandler<ListOptionsQuery, IReadOnlyList<OptionDto>>
{
    public async Task<IReadOnlyList<OptionDto>> Handle(
        ListOptionsQuery request,
        CancellationToken ct = default)
    {
        var entries = await catalogStore.ListAsync<OptionDefinition>(ct);

        var shown = entries
            .Where(x => x.IsActive || !request.ActiveOnly)
            .Select(OptionDto.From)
            .ToList();

        return shown;
    }
}
