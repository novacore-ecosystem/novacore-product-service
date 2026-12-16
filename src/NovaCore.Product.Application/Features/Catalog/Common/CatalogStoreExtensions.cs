using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Common;

internal static class CatalogStoreExtensions
{
    /// <summary>
    /// Reads an entry of the named kind
    /// </summary>
    /// <param name="store">Store</param>
    /// <param name="kind">Kind</param>
    /// <param name="id">Entry id</param>
    /// <returns>The entry</returns>
    internal static async Task<CatalogEntry> FindAsync(
        this ICatalogStore store,
        CatalogKind kind,
        Guid id,
        CancellationToken ct)
    {
        CatalogEntry? entry = kind switch
        {
            CatalogKind.Categories => await store.FindAsync<Category>(id, ct),
            CatalogKind.Brands => await store.FindAsync<Brand>(id, ct),
            CatalogKind.Tags => await store.FindAsync<Tag>(id, ct),
            CatalogKind.Collections => await store.FindAsync<Collection>(
                id,
                ct),
            CatalogKind.Options => await store.FindAsync<OptionDefinition>(
                id,
                ct),
            CatalogKind.SpecificationGroups => await store.FindAsync<SpecificationGroup>(
                id,
                ct),
            CatalogKind.Specifications => await store.FindAsync<SpecificationDefinition>(
                id,
                ct),
            CatalogKind.Warranties => await store.FindAsync<WarrantyPolicy>(
                id,
                ct),
            _ => null,
        };

        return entry
            ?? throw new NotFoundException(kind.ToString(), id);
    }
}
