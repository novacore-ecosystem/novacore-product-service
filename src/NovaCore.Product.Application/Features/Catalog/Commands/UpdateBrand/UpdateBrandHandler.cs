using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateBrand;

public sealed class UpdateBrandHandler(
    ICatalogStore catalogStore) : ICommandHandler<UpdateBrandCommand>
{
    public async Task Handle(
        UpdateBrandCommand request,
        CancellationToken ct = default)
    {
        var brand = await catalogStore.FindAsync<Brand>(request.Id, ct)
            ?? throw new NotFoundException(nameof(Brand), request.Id);

        var slug = SlugText.Choose(request.Slug, request.Name);
        var brands = await catalogStore.ListAsync<Brand>(ct);
        if (brands.Any(x => x.Slug == slug && x.Id != brand.Id))
            throw new ConflictException($"The slug '{slug.Value}' is already used.");

        brand.Describe(
            request.Name,
            request.Description,
            request.SortOrder);
        brand.Present(
            slug,
            request.LogoUrl,
            request.Website,
            request.Country,
            request.IsFeatured);
        brand.Translate(request.Translations);
        await catalogStore.SaveAsync(ct);
    }
}
