using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;
using NovaCore.Product.Application.Features.Catalog.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateCategory;

public sealed class UpdateCategoryHandler(
    ICatalogStore catalogStore) : ICommandHandler<UpdateCategoryCommand>
{
    public async Task Handle(
        UpdateCategoryCommand request,
        CancellationToken ct = default)
    {
        var category = await catalogStore.FindAsync<Category>(request.Id, ct)
            ?? throw new NotFoundException(nameof(Category), request.Id);

        var slug = SlugText.Choose(request.Slug, request.Name);
        var categories = await catalogStore.ListAsync<Category>(ct);
        CategoryRules.EnsureSlugFree(
            categories,
            slug,
            category.Id);
        CategoryRules.EnsureParent(
            categories,
            request.ParentId,
            category.Id);

        category.Describe(
            request.Name,
            request.Description,
            request.SortOrder);
        category.Present(slug, request.ImageUrl);
        category.MoveTo(request.ParentId);
        category.Translate(request.Translations);
        await catalogStore.SaveAsync(ct);
    }
}
