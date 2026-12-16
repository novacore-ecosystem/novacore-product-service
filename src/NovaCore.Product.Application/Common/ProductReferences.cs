using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Common;

/// <summary>
/// Checks that what a product points to exists and fits
/// </summary>
public sealed class ProductReferences(
    ICatalogStore catalogStore,
    IProductReadService productReadService)
{
    /// <summary>
    /// Stops unknown brands
    /// </summary>
    /// <param name="brandId">Brand id</param>
    public async Task EnsureBrandAsync(
        Guid? brandId,
        CancellationToken ct)
    {
        if (brandId is null) return;

        await EnsureEntriesAsync<Brand>([brandId.Value], ct);
    }

    /// <summary>
    /// Stops unknown catalog entries
    /// </summary>
    /// <param name="ids">Entry ids</param>
    public async Task EnsureEntriesAsync<TEntry>(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct)
        where TEntry : CatalogEntry
    {
        var found = await catalogStore.ListByIdsAsync<TEntry>(ids, ct);
        var foundIds = found
            .Select(x => x.Id)
            .ToHashSet();
        var missing = ids
            .Where(x => !foundIds.Contains(x))
            .ToList();
        if (missing.Count > 0)
            throw new NotFoundException(typeof(TEntry).Name, missing[0]);
    }

    /// <summary>
    /// Stops unknown choices and values of another choice
    /// </summary>
    /// <param name="options">Options</param>
    public async Task EnsureOptionsAsync(
        IReadOnlyList<OptionData> options,
        CancellationToken ct)
    {
        var ids = options
            .Select(x => x.OptionDefinitionId)
            .ToList();
        var definitions = await catalogStore.ListByIdsAsync<OptionDefinition>(
            ids,
            ct);
        var byId = definitions.ToDictionary(x => x.Id);

        foreach (var option in options)
        {
            var definition = byId.GetValueOrDefault(option.OptionDefinitionId)
                ?? throw new NotFoundException(nameof(OptionDefinition), option.OptionDefinitionId);
            if (!OffersAll(definition, option.ValueIds))
                throw new BadRequestException($"A value does not belong to '{definition.Name}'.");
        }
    }

    /// <summary>
    /// Stops unknown properties and values of the wrong type
    /// </summary>
    /// <param name="specifications">Specifications</param>
    public async Task EnsureSpecificationsAsync(
        IReadOnlyList<SpecificationData> specifications,
        CancellationToken ct)
    {
        var ids = specifications
            .Select(x => x.DefinitionId)
            .ToList();
        var definitions = await catalogStore.ListByIdsAsync<SpecificationDefinition>(
            ids,
            ct);
        var byId = definitions.ToDictionary(x => x.Id);

        foreach (var specification in specifications)
        {
            var definition = byId.GetValueOrDefault(specification.DefinitionId)
                ?? throw new NotFoundException(nameof(SpecificationDefinition), specification.DefinitionId);
            if (!definition.Accepts(specification.Value))
                throw new BadRequestException($"'{specification.Value}' is not a valid value of '{definition.Name}'.");
        }
    }

    /// <summary>
    /// Stops a SKU that another product uses
    /// </summary>
    /// <param name="sku">SKU</param>
    /// <param name="productId">Product the SKU is written on</param>
    public async Task EnsureSkuFreeAsync(
        string? sku,
        Guid? productId,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(sku)) return;

        var taken = await productReadService.ListTakenSkusAsync(
            [sku.Trim().ToUpperInvariant()],
            productId,
            ct);
        if (taken.Count > 0)
            throw new ConflictException($"The SKU '{taken[0]}' is already used.");
    }

    /// <summary>
    /// Stops removing what a bundle of another product is made of
    /// </summary>
    /// <param name="variantIds">Variant ids</param>
    public async Task EnsureNotInBundleAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct)
    {
        var isInBundle = await productReadService.IsInBundleAsync(
            variantIds,
            ct);
        if (isInBundle)
            throw new ConflictException("A bundle is made of it; change the bundle first.");
    }

    /// <summary>
    /// Whether the product offers every chosen value
    /// </summary>
    /// <param name="definition">Definition</param>
    /// <param name="valueIds">Value ids</param>
    /// <returns>True when all are offered</returns>
    private static bool OffersAll(
        OptionDefinition definition,
        IReadOnlyList<Guid> valueIds)
        => valueIds.All(id => definition.Values.Any(value => value.Id == id));
}
