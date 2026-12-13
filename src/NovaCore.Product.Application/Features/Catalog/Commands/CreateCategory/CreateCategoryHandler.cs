using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;
using NovaCore.Product.Application.Features.Catalog.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateCategory;

public sealed class CreateCategoryHandler(
    ICatalogStore catalogStore) : ICommandHandler<CreateCategoryCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateCategoryCommand request,
        CancellationToken ct = default)
    {
        var slug = SlugText.Choose(request.Slug, request.Name);
        var categories = await catalogStore.ListAsync<Category>(ct);
        CategoryRules.EnsureSlugFree(
            categories,
            slug,
            exceptId: null);
        CategoryRules.EnsureParent(
            categories,
            request.ParentId,
            categoryId: null);

        var category = Category.Create(
            slug,
            request.Name,
            request.Description,
            request.SortOrder);
        category.Present(slug, request.ImageUrl);
        category.MoveTo(request.ParentId);
        category.Translate(request.Translations);
        await catalogStore.AddAsync(category, ct);

        return category.Id;
    }
}
