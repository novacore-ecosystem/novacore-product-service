namespace NovaCore.Product.Application.Features.Catalog.Common;

internal static class CategoryRules
{
    /// <summary>
    /// Stops two categories at one address
    /// </summary>
    /// <param name="categories">Every category</param>
    /// <param name="slug">Slug</param>
    /// <param name="exceptId">Category that may keep it</param>
    internal static void EnsureSlugFree(
        IReadOnlyList<Category> categories,
        CatalogSlug slug,
        Guid? exceptId)
    {
        if (categories.Any(x => x.Slug == slug && x.Id != exceptId))
            throw new ConflictException($"The slug '{slug.Value}' is already used.");
    }

    /// <summary>
    /// Stops an unknown parent and a tree that loops
    /// </summary>
    /// <param name="categories">Every category</param>
    /// <param name="parentId">Wanted parent</param>
    /// <param name="categoryId">Category being moved</param>
    internal static void EnsureParent(
        IReadOnlyList<Category> categories,
        Guid? parentId,
        Guid? categoryId)
    {
        var byId = categories.ToDictionary(x => x.Id);
        var currentId = parentId;
        while (currentId is not null)
        {
            if (currentId == categoryId)
                throw new BadRequestException("A category cannot be placed under itself.");

            var current = byId.GetValueOrDefault(currentId.Value)
                ?? throw new NotFoundException(nameof(Category), currentId.Value);
            currentId = current.ParentId;
        }
    }
}
