using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateTag;

public sealed class CreateTagHandler(
    ICatalogStore catalogStore) : ICommandHandler<CreateTagCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateTagCommand request,
        CancellationToken ct = default)
    {
        var slug = SlugText.Choose(request.Slug, request.Name);
        var tags = await catalogStore.ListAsync<Tag>(ct);
        if (tags.Any(x => x.Slug == slug))
            throw new ConflictException($"The slug '{slug.Value}' is already used.");

        var tag = Tag.Create(
            slug,
            request.Name,
            request.Description,
            request.SortOrder);
        tag.Present(slug, request.Color);
        tag.Translate(request.Translations);
        await catalogStore.AddAsync(tag, ct);

        return tag.Id;
    }
}
