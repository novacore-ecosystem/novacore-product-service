using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Persistence.Engine;

namespace NovaCore.Product.Persistence.Contexts.Catalog;

public sealed class CatalogStore(
    ProductDbContext context,
    IUnitOfWork unitOfWork) : ICatalogStore, IPersistenceService
{
    public async Task<TEntry?> FindAsync<TEntry>(
        Guid id,
        CancellationToken ct = default)
        where TEntry : CatalogEntry
    {
        return await context
            .Set<TEntry>()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyList<TEntry>> ListAsync<TEntry>(
        CancellationToken ct = default)
        where TEntry : CatalogEntry
    {
        return await context
            .Set<TEntry>()
            .AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<TEntry>> ListByIdsAsync<TEntry>(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct = default)
        where TEntry : CatalogEntry
    {
        if (ids.Count == 0) return [];

        return await context
            .Set<TEntry>()
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(ct);
    }

    public async Task<bool> IsUsedAsync(
        CatalogEntry entry,
        CancellationToken ct = default)
    {
        var id = entry.Id;

        return entry switch
        {
            Category => await context
                .Set<ProductCategoryLink>()
                .AnyAsync(x => x.CategoryId == id, ct)
                || await context.Categories.AnyAsync(x => x.ParentId == id, ct),
            Brand => await context.Products.AnyAsync(x => x.BrandId == id, ct),
            Tag => await context
                .Set<ProductTagLink>()
                .AnyAsync(x => x.TagId == id, ct),
            Collection => await context
                .Set<ProductCollectionLink>()
                .AnyAsync(x => x.CollectionId == id, ct),
            OptionDefinition => await context
                .Set<ProductOption>()
                .AnyAsync(x => x.OptionDefinitionId == id, ct),
            SpecificationGroup => await context.SpecificationDefinitions.AnyAsync(
                x => x.GroupId == id,
                ct),
            SpecificationDefinition => await context
                .Set<ProductSpecification>()
                .AnyAsync(x => x.DefinitionId == id, ct),
            WarrantyPolicy => await context
                .Set<ProductVariant>()
                .AnyAsync(x => x.WarrantyPolicyId == id, ct),
            _ => throw new InvalidOperationException($"Unknown catalog entry {entry.GetType().Name}."),
        };
    }

    public async Task<bool> IsValueUsedAsync(
        Guid valueId,
        CancellationToken ct = default)
    {
        return await context
            .Set<ProductOption>()
            .AnyAsync(x => x.ValueIds.Contains(valueId), ct);
    }

    public async Task AddAsync(
        CatalogEntry entry,
        CancellationToken ct = default)
    {
        context.Add(entry);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SaveAsync(CancellationToken ct = default)
    {
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(
        CatalogEntry entry,
        CancellationToken ct = default)
    {
        context.Remove(entry);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
