using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Abstractions.Stock;
using NovaCore.Product.Application.Features.Products.DTOs;

namespace NovaCore.Product.Application.Features.Products.Common;

/// <summary>
/// Puts together what a customer sees of a product
/// </summary>
public sealed class PublishedProductBuilder(
    ICatalogStore catalogStore,
    IProductReadService productReadService,
    IStockReader stockReader)
{
    /// <summary>
    /// Builds the view in one language
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="language">Language code</param>
    /// <returns>The DTO</returns>
    public async Task<PublishedProductDto> BuildAsync(
        ProductItem product,
        string? language,
        CancellationToken ct)
    {
        var brand = await ReadBrandAsync(
            product,
            language,
            ct);
        var variants = await ReadVariantsAsync(
            product,
            language,
            ct);
        var options = await ReadOptionsAsync(
            product,
            language,
            ct);
        var specifications = await ReadSpecificationsAsync(
            product,
            language,
            ct);
        var related = await ReadRelatedAsync(
            product,
            language,
            ct);

        var media = product.Media
            .OrderBy(x => x.SortOrder)
            .Select(MediaDto.From)
            .ToList();
        var categoryIds = product.Categories
            .Select(x => x.CategoryId)
            .ToList();
        var tagIds = product.Tags
            .Select(x => x.TagId)
            .ToList();
        var name = Localized.Text(
            product.Translations,
            language,
            product.Name,
            x => x.Name);
        var summary = Localized.Text(
            product.Translations,
            language,
            product.Summary,
            x => x.Summary);
        var description = Localized.Text(
            product.Translations,
            language,
            product.Description,
            x => x.Description);
        var seoTitle = Localized.Text(
            product.Translations,
            language,
            product.SeoTitle,
            x => x.SeoTitle);
        var seoDescription = Localized.Text(
            product.Translations,
            language,
            product.SeoDescription,
            x => x.SeoDescription);

        return new PublishedProductDto(
            product.Id,
            name,
            product.Slug.Value,
            product.Kind,
            summary,
            description,
            product.IsFeatured,
            seoTitle,
            seoDescription,
            brand,
            variants,
            options,
            specifications,
            media,
            categoryIds,
            tagIds,
            related);
    }

    /// <summary>
    /// Reads the brand when it is still shown
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="language">Language code</param>
    /// <returns>The brand, or null</returns>
    private async Task<PublishedBrandDto?> ReadBrandAsync(
        ProductItem product,
        string? language,
        CancellationToken ct)
    {
        if (product.BrandId is null) return null;

        var brand = await catalogStore.FindAsync<Brand>(
            product.BrandId.Value,
            ct);
        if (brand is not { IsActive: true }) return null;

        return new PublishedBrandDto(
            brand.Id,
            Name(brand, language),
            brand.Slug.Value,
            brand.LogoUrl);
    }

    /// <summary>
    /// Reads the variants on sale with stock, warranty and contents
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="language">Language code</param>
    /// <returns>A collection of variants</returns>
    private async Task<List<PublishedVariantDto>> ReadVariantsAsync(
        ProductItem product,
        string? language,
        CancellationToken ct)
    {
        var active = product.Variants
            .Where(x => x.IsActive)
            .OrderBy(x => x.SortOrder)
            .ToList();
        var counted = active
            .Where(x => x.TracksStock || x.IsBundle)
            .Select(x => x.Id)
            .ToList();
        var levels = await stockReader.ReadAsync(counted, ct);

        var warrantyIds = active
            .Where(x => x.WarrantyPolicyId is not null)
            .Select(x => x.WarrantyPolicyId!.Value)
            .Distinct()
            .ToList();
        var policies = await catalogStore.ListByIdsAsync<WarrantyPolicy>(
            warrantyIds,
            ct);
        var warranties = policies.ToDictionary(
            x => x.Id,
            x => ToWarranty(x, language));

        var contents = await ReadContentsAsync(
            active,
            language,
            ct);

        var variants = active
            .Select(x => new PublishedVariantDto(
                x.Id,
                Localized.Text(
                    x.Translations,
                    language,
                    x.Name,
                    t => t.Name),
                x.Sku,
                x.Price,
                x.CompareAtPrice,
                x.Currency,
                x.IsDefault,
                x.OptionValueIds,
                StockDto.From(x, levels),
                x.WarrantyPolicyId is null
                    ? null
                    : warranties.GetValueOrDefault(x.WarrantyPolicyId.Value),
                ToBundleItems(x, contents)))
            .ToList();

        return variants;
    }

    /// <summary>
    /// Names what the bundles are made of
    /// </summary>
    /// <param name="variants">Variants</param>
    /// <param name="language">Language code</param>
    /// <returns>Names by variant id</returns>
    private async Task<Dictionary<Guid, string>> ReadContentsAsync(
        IReadOnlyList<ProductVariant> variants,
        string? language,
        CancellationToken ct)
    {
        var lines = variants
            .SelectMany(x => x.BundleItems)
            .ToList();
        if (lines.Count == 0) return [];

        var variantIds = lines
            .Select(x => x.ComponentVariantId)
            .Distinct()
            .ToList();
        var productIds = lines
            .Select(x => x.ComponentProductId)
            .Distinct()
            .ToList();
        var components = await productReadService.ListVariantsAsync(
            variantIds,
            ct);
        var products = await productReadService.ListByIdsAsync(productIds, ct);
        var names = products.ToDictionary(
            x => x.Id,
            x => Localized.Text(
                x.Translations,
                language,
                x.Name,
                t => t.Name));

        return components.ToDictionary(
            x => x.Id,
            x => ToContentName(
                names.GetValueOrDefault(x.ProductId) ?? string.Empty,
                x,
                language));
    }

    /// <summary>
    /// Reads the choices and the values the product offers
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="language">Language code</param>
    /// <returns>A collection of choices</returns>
    private async Task<List<PublishedChoiceDto>> ReadOptionsAsync(
        ProductItem product,
        string? language,
        CancellationToken ct)
    {
        var ids = product.Options
            .Select(x => x.OptionDefinitionId)
            .ToList();
        var definitions = await catalogStore.ListByIdsAsync<OptionDefinition>(
            ids,
            ct);
        var byId = definitions.ToDictionary(x => x.Id);

        var choices = product.Options
            .OrderBy(x => x.SortOrder)
            .Where(x => byId.ContainsKey(x.OptionDefinitionId))
            .Select(x => ToChoice(
                byId[x.OptionDefinitionId],
                x.ValueIds,
                language))
            .ToList();

        return choices;
    }

    /// <summary>
    /// Reads the described properties with their names and groups
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="language">Language code</param>
    /// <returns>A collection of properties</returns>
    private async Task<List<PublishedSpecificationDto>> ReadSpecificationsAsync(
        ProductItem product,
        string? language,
        CancellationToken ct)
    {
        var ids = product.Specifications
            .Select(x => x.DefinitionId)
            .ToList();
        var definitions = await catalogStore.ListByIdsAsync<SpecificationDefinition>(
            ids,
            ct);
        var byId = definitions.ToDictionary(x => x.Id);

        var groupIds = definitions
            .Select(x => x.GroupId)
            .Distinct()
            .ToList();
        var groups = await catalogStore.ListByIdsAsync<SpecificationGroup>(
            groupIds,
            ct);
        var groupNames = groups.ToDictionary(x => x.Id, x => Name(x, language));

        var specifications = product.Specifications
            .OrderBy(x => x.SortOrder)
            .Where(x => byId.ContainsKey(x.DefinitionId))
            .Select(x => new PublishedSpecificationDto(
                groupNames.GetValueOrDefault(
                    byId[x.DefinitionId].GroupId) ?? string.Empty,
                Name(byId[x.DefinitionId], language),
                x.Value,
                byId[x.DefinitionId].Unit))
            .ToList();

        return specifications;
    }

    /// <summary>
    /// Reads the linked products that are on sale
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="language">Language code</param>
    /// <returns>A collection of products</returns>
    private async Task<List<PublishedProductListItemDto>> ReadRelatedAsync(
        ProductItem product,
        string? language,
        CancellationToken ct)
    {
        var ids = product.Relations
            .OrderBy(x => x.Priority)
            .Select(x => x.TargetProductId)
            .Distinct()
            .ToList();
        if (ids.Count == 0) return [];

        var targets = await productReadService.ListByIdsAsync(ids, ct);
        var related = targets
            .Where(x => x.Status == ProductStatus.Published)
            .Select(x => PublishedProductListItemDto.From(x, language))
            .ToList();

        return related;
    }

    /// <summary>
    /// Picks the name in the language asked for
    /// </summary>
    /// <param name="entry">Entry</param>
    /// <param name="language">Language</param>
    /// <returns>The name</returns>
    private static string Name(
        CatalogEntry entry,
        string? language)
        => Localized.Text(
            entry.Translations,
            language,
            entry.Name,
            x => x.Name);

    /// <summary>
    /// Shapes a warranty for shoppers
    /// </summary>
    /// <param name="policy">Policy</param>
    /// <param name="language">Language</param>
    /// <returns>The warranty</returns>
    private static PublishedWarrantyDto ToWarranty(
        WarrantyPolicy policy,
        string? language)
        => new(
            Name(policy, language),
            Localized.Text(
                policy.Translations,
                language,
                policy.Description,
                x => x.Description),
            policy.Type,
            policy.Duration,
            policy.DurationUnit);

    /// <summary>
    /// Shapes a chosen value for shoppers
    /// </summary>
    /// <param name="definition">Definition</param>
    /// <param name="offered">Offered</param>
    /// <param name="language">Language</param>
    /// <returns>The choice</returns>
    private static PublishedChoiceDto ToChoice(
        OptionDefinition definition,
        IReadOnlyList<Guid> offered,
        string? language)
        => new(
            definition.Id,
            Name(definition, language),
            [.. definition.Values
                .Where(x => offered.Contains(x.Id))
                .OrderBy(x => x.SortOrder)
                .Select(x => new PublishedChoiceValueDto(
                    x.Id,
                    Localized.Text(
                        x.Translations,
                        language,
                        x.Name,
                        t => t.Name)))]);

    /// <summary>
    /// Names a part of a bundle
    /// </summary>
    /// <param name="productName">Product name</param>
    /// <param name="variant">Variant</param>
    /// <param name="language">Language</param>
    /// <returns>The name</returns>
    private static string ToContentName(
        string productName,
        ProductVariant variant,
        string? language)
    {
        if (variant.Name == "Default") return productName;

        var variantName = Localized.Text(
            variant.Translations,
            language,
            variant.Name,
            x => x.Name);

        return $"{productName} - {variantName}";
    }

    /// <summary>
    /// Shapes the parts of a bundle for shoppers
    /// </summary>
    /// <param name="variant">Variant</param>
    /// <param name="names">Names</param>
    /// <returns>A collection of parts</returns>
    private static List<PublishedBundleItemDto> ToBundleItems(
        ProductVariant variant,
        Dictionary<Guid, string> names)
        => [.. variant.BundleItems
            .OrderBy(x => x.SortOrder)
            .Select(x => new PublishedBundleItemDto(
                x.ComponentProductId,
                x.ComponentVariantId,
                names.GetValueOrDefault(x.ComponentVariantId) ?? string.Empty,
                x.Quantity,
                x.Note))];
}
