using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Catalog.DTOs;

namespace NovaCore.Product.Application.Features.Catalog.Queries.ListTags;

public sealed class ListTagsHandler(
    ICatalogStore catalogStore) : IQueryHandler<ListTagsQuery, IReadOnlyList<TagDto>>
{
    public async Task<IReadOnlyList<TagDto>> Handle(
        ListTagsQuery request,
        CancellationToken ct = default)
    {
        var entries = await catalogStore.ListAsync<Tag>(ct);

        var shown = entries
            .Where(x => x.IsActive || !request.ActiveOnly)
            .Select(TagDto.From)
            .ToList();

        return shown;
    }
}
