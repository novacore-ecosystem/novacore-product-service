using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListBrands;

public sealed class ListBrandsHandler(
    ICatalogStore catalogStore) : IQueryHandler<ListBrandsQuery, IReadOnlyList<BrandDto>>
{
    public async Task<IReadOnlyList<BrandDto>> Handle(
        ListBrandsQuery request,
        CancellationToken ct = default)
    {
        var entries = await catalogStore.ListAsync<Brand>(ct);

        var shown = entries
            .Where(x => x.IsActive || !request.ActiveOnly)
            .Select(BrandDto.From)
            .ToList();

        return shown;
    }
}
