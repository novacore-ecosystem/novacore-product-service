using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateBrand;

public sealed class CreateBrandHandler(
    ICatalogStore catalogStore) : ICommandHandler<CreateBrandCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateBrandCommand request,
        CancellationToken ct = default)
    {
        var slug = SlugText.Choose(request.Slug, request.Name);
        var brands = await catalogStore.ListAsync<Brand>(ct);
        if (brands.Any(x => x.Slug == slug))
            throw new ConflictException($"The slug '{slug.Value}' is already used.");

        var brand = Brand.Create(
            slug,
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
        await catalogStore.AddAsync(brand, ct);

        return brand.Id;
    }
}
