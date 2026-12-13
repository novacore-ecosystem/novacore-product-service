using NovaCore.Product.Domain.Catalog;

namespace NovaCore.Product.Application.Abstractions.Persistence;

public interface ICatalogStore
{
    /// <summary>
    /// Reads an entry to show or change it.
    /// </summary>
    /// <param name="id">Entry id</param>
    /// <returns>The entry, or null</returns>
    Task<TEntry?> FindAsync<TEntry>(
        Guid id,
        CancellationToken ct = default)
        where TEntry : CatalogEntry;

    /// <summary>
    /// Lists every entry of a kind in display order.
    /// </summary>
    /// <returns>A collection of entries</returns>
    Task<IReadOnlyList<TEntry>> ListAsync<TEntry>(CancellationToken ct = default)
        where TEntry : CatalogEntry;

    /// <summary>
    /// Lists the entries that exist among the ids.
    /// </summary>
    /// <param name="ids">Entry ids</param>
    /// <returns>A collection of entries</returns>
    Task<IReadOnlyList<TEntry>> ListByIdsAsync<TEntry>(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct = default)
        where TEntry : CatalogEntry;

    /// <summary>
    /// Whether a product or another entry depends on this one.
    /// </summary>
    /// <param name="entry">Entry</param>
    /// <returns>True when in use</returns>
    Task<bool> IsUsedAsync(
        CatalogEntry entry,
        CancellationToken ct = default);

    /// <summary>
    /// Whether a product offers an option value.
    /// </summary>
    /// <param name="valueId">Value id</param>
    /// <returns>True when in use</returns>
    Task<bool> IsValueUsedAsync(
        Guid valueId,
        CancellationToken ct = default);

    /// <summary>
    /// Saves a new entry.
    /// </summary>
    /// <param name="entry">Entry</param>
    Task AddAsync(
        CatalogEntry entry,
        CancellationToken ct = default);

    /// <summary>
    /// Saves the changes made to entries read from here.
    /// </summary>
    Task SaveAsync(CancellationToken ct = default);

    /// <summary>
    /// Deletes an entry.
    /// </summary>
    /// <param name="entry">Entry</param>
    Task RemoveAsync(
        CatalogEntry entry,
        CancellationToken ct = default);
}
