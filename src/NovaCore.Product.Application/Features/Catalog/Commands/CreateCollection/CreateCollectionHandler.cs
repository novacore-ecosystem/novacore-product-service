using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateCollection;

public sealed class CreateCollectionHandler(
    ICatalogStore catalogStore) : ICommandHandler<CreateCollectionCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateCollectionCommand request,
        CancellationToken ct = default)
    {
        var slug = SlugText.Choose(request.Slug, request.Name);
        var collections = await catalogStore.ListAsync<Collection>(ct);
        if (collections.Any(x => x.Slug == slug))
            throw new ConflictException($"The slug '{slug.Value}' is already used.");

        var collection = Collection.Create(
            slug,
            request.Name,
            request.Description,
            request.SortOrder);
        collection.Present(
            slug,
            request.BannerUrl,
            request.StartAt?.ToUniversalTime(),
            request.EndAt?.ToUniversalTime());
        collection.Translate(request.Translations);
        await catalogStore.AddAsync(collection, ct);

        return collection.Id;
    }
}
