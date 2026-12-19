using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Persistence.Engine;

namespace NovaCore.Product.Persistence.Contexts.Products.Read;

public sealed class ProductReadService(
    ProductDbContext context) : IProductReadService, IPersistenceService
{
    public async Task<ProductItem?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Products
            .AsNoTracking()
            .IncludeAll()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<ProductItem?> FindBySlugAsync(
        ProductSlug slug,
        CancellationToken ct = default)
    {
        return await context.Products
            .AsNoTracking()
            .IncludeAll()
            .FirstOrDefaultAsync(x => x.Slug == slug, ct);
    }

    public async Task<PaginatedResult<ProductItem>> SearchAsync(
        ProductFilter filter,
        CancellationToken ct = default)
    {
        var query = context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Text))
        {
            var pattern = LikePattern.Contains(filter.Text);
            query = query.Where(x => EF.Functions.ILike(x.Name, pattern)
                || EF.Functions.ILike(x.Summary, pattern)
                || x.Variants.Any(v => EF.Functions.ILike(v.Sku, pattern)));
        }

        if (filter.Kind is not null)
            query = query.Where(x => x.Kind == filter.Kind);
        if (filter.Status is not null)
            query = query.Where(x => x.Status == filter.Status);
        if (filter.BrandId is not null)
            query = query.Where(x => x.BrandId == filter.BrandId);
        if (filter.IsFeatured is not null)
            query = query.Where(x => x.IsFeatured == filter.IsFeatured);
        if (filter.TagId is not null)
            query = query.Where(x => x.Tags.Any(t => t.TagId == filter.TagId));
        if (filter.CollectionId is not null)
            query = query.Where(x => x.Collections.Any(c => c.CollectionId == filter.CollectionId));
        if (filter.CategoryId is not null)
        {
            var categoryIds = await ListWithDescendantsAsync(
                filter.CategoryId.Value,
                ct);
            query = query.Where(x => x.Categories.Any(c => categoryIds.Contains(c.CategoryId)));
        }

        return await query
            .IncludeListed()
            .OrderBy(x => x.SortOrder)
            .ThenByDescending(x => x.Id)
            .ToPageAsync(
                filter.Page,
                filter.PageSize,
                ct);
    }

    public async Task<IReadOnlyList<ProductItem>> ListByIdsAsync(
        IReadOnlyList<Guid> ids,
        CancellationToken ct = default)
    {
        var products = await context.Products
            .AsNoTracking()
            .IncludeListed()
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(ct);
        var positions = ids
            .Select((id, index) => (id, index))
            .ToDictionary(x => x.id, x => x.index);

        return [.. products.OrderBy(x => positions[x.Id])];
    }

    public async Task<IReadOnlyList<Guid>> ListIdsAsync(
        Guid? afterId,
        int limit,
        CancellationToken ct = default)
    {
        var query = context.Products.AsNoTracking();
        if (afterId is not null)
            query = query.Where(x => x.Id > afterId.Value);

        return await query
            .OrderBy(x => x.Id)
            .Select(x => x.Id)
            .Take(limit)
            .ToListAsync(ct);
    }

    public async Task<bool> IsSlugTakenAsync(
        ProductSlug slug,
        Guid? exceptProductId = null,
        CancellationToken ct = default)
    {
        return await context.Products
            .AnyAsync(x => x.Slug == slug && x.Id != exceptProductId, ct);
    }

    public async Task<IReadOnlyList<string>> ListTakenSkusAsync(
        IReadOnlyCollection<string> skus,
        Guid? exceptProductId = null,
        CancellationToken ct = default)
    {
        return await context
            .Set<ProductVariant>()
            .Where(x => skus.Contains(x.Sku) && x.ProductId != exceptProductId)
            .Select(x => x.Sku)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ProductVariant>> ListVariantsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default)
    {
        return await context
            .Set<ProductVariant>()
            .AsNoTracking()
            .Include(x => x.BundleItems)
            .Where(x => variantIds.Contains(x.Id) && context.Products.Any(p => p.Id == x.ProductId))
            .ToListAsync(ct);
    }

    public async Task<bool> IsInBundleAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default)
    {
        var bundles = context
            .Set<ProductVariant>()
            .Where(v => context.Products.Any(p => p.Id == v.ProductId));

        return await context
            .Set<ProductBundleItem>()
            .AnyAsync(
                x => variantIds.Contains(x.ComponentVariantId)
                    && !variantIds.Contains(x.VariantId)
                    && bundles.Any(v => v.Id == x.VariantId),
                ct);
    }

    /// <summary>
    /// Lists a category and everything under it
    /// </summary>
    /// <param name="categoryId">Category id</param>
    /// <returns>A collection of ids</returns>
    private async Task<List<Guid>> ListWithDescendantsAsync(
        Guid categoryId,
        CancellationToken ct)
    {
        var categories = await context.Categories
            .Select(x => new { x.Id, x.ParentId })
            .ToListAsync(ct);
        var children = categories.ToLookup(x => x.ParentId, x => x.Id);

        List<Guid> ids = [categoryId];
        for (var i = 0; i < ids.Count; i++)
        {
            var below = children[ids[i]]
                .Where(x => !ids.Contains(x));
            ids.AddRange([.. below]);
        }

        return ids;
    }
}
