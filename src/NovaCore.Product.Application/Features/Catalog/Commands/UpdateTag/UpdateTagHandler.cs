using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateTag;

public sealed class UpdateTagHandler(
    ICatalogStore catalogStore) : ICommandHandler<UpdateTagCommand>
{
    public async Task Handle(
        UpdateTagCommand request,
        CancellationToken ct = default)
    {
        var tag = await catalogStore.FindAsync<Tag>(request.Id, ct)
            ?? throw new NotFoundException(nameof(Tag), request.Id);

        var slug = SlugText.Choose(request.Slug, request.Name);
        var tags = await catalogStore.ListAsync<Tag>(ct);
        if (tags.Any(x => x.Slug == slug && x.Id != tag.Id))
            throw new ConflictException($"The slug '{slug.Value}' is already used.");

        tag.Describe(
            request.Name,
            request.Description,
            request.SortOrder);
        tag.Present(slug, request.Color);
        tag.Translate(request.Translations);
        await catalogStore.SaveAsync(ct);
    }
}
