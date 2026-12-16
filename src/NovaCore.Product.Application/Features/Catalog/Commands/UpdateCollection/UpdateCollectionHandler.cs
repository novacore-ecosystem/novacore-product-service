using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateCollection;

public sealed class UpdateCollectionHandler(
    ICatalogStore catalogStore) : ICommandHandler<UpdateCollectionCommand>
{
    public async Task Handle(
        UpdateCollectionCommand request,
        CancellationToken ct = default)
    {
        var collection = await catalogStore.FindAsync<Collection>(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Collection), request.Id);

        var slug = SlugText.Choose(request.Slug, request.Name);
        var collections = await catalogStore.ListAsync<Collection>(ct);
        if (collections.Any(x => x.Slug == slug && x.Id != collection.Id))
            throw new ConflictException($"The slug '{slug.Value}' is already used.");

        collection.Describe(
            request.Name,
            request.Description,
            request.SortOrder);
        collection.Present(
            slug,
            request.BannerUrl,
            request.StartAt?.ToUniversalTime(),
            request.EndAt?.ToUniversalTime());
        collection.Translate(request.Translations);
        await catalogStore.SaveAsync(ct);
    }
}
