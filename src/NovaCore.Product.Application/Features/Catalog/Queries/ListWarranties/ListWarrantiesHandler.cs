using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListWarranties;

public sealed class ListWarrantiesHandler(
    ICatalogStore catalogStore) : IQueryHandler<ListWarrantiesQuery, IReadOnlyList<WarrantyDto>>
{
    public async Task<IReadOnlyList<WarrantyDto>> Handle(
        ListWarrantiesQuery request,
        CancellationToken ct = default)
    {
        var entries = await catalogStore.ListAsync<WarrantyPolicy>(ct);

        var shown = entries
            .Where(x => x.IsActive || !request.ActiveOnly)
            .Select(WarrantyDto.From)
            .ToList();

        return shown;
    }
}
