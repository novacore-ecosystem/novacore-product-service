using NovaCore.Product.Domain.Products.Enums;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.Domain.Products;

/// <summary>
/// Anything offered for sale: goods, a digital file, a service or a subscription
/// </summary>
/// <remarks>
/// It always has at least one variant, which is what is priced and sold.
/// </remarks>
public sealed class ProductItem : AggregateRoot<Guid>, IAuditable, ISoftDeleteEntity
{
    /// <summary>Longest name</summary>
    public const int MaxNameLength = 300;
    /// <summary>Longest summary</summary>
    public const int MaxSummaryLength = 1000;
    /// <summary>Longest description</summary>
    public const int MaxDescriptionLength = 50000;
    /// <summary>Longest search engine title</summary>
    public const int MaxSeoTitleLength = 200;
    /// <summary>Longest search engine description</summary>
    public const int MaxSeoDescriptionLength = 500;

    /// <summary>Name in the default language</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Address of the product</summary>
    public Slug Slug { get; private set; } = null!;
    /// <summary>What kind of thing is offered</summary>
    public ProductKind Kind { get; private set; }
    /// <summary>Where it is in its life</summary>
    public ProductStatus Status { get; private set; }
    /// <summary>Short introduction</summary>
    public string Summary { get; private set; } = string.Empty;
    /// <summary>Full description</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Brand it is sold under</summary>
    public Guid? BrandId { get; private set; }
    /// <summary>Whether it is highlighted</summary>
    public bool IsFeatured { get; private set; }
    /// <summary>Position in lists</summary>
    public int SortOrder { get; private set; }
    /// <summary>When it was first published</summary>
    public DateTime? PublishedAt { get; private set; }
    /// <summary>Title for search engines</summary>
    public string SeoTitle { get; private set; } = string.Empty;
    /// <summary>Description for search engines</summary>
    public string SeoDescription { get; private set; } = string.Empty;
    /// <summary>Whether it was removed</summary>
    public bool IsDeleted { get; private set; }
    /// <summary>When it was removed</summary>
    public DateTime? DeletedAt { get; private set; }
    /// <summary>Text of other languages</summary>
    public Dictionary<string, Translation> Translations { get; private set; } = [];
    /// <summary>What can be bought</summary>
    public ICollection<ProductVariant> Variants { get; private set; } = [];
    /// <summary>Choices the variants differ in</summary>
    public ICollection<ProductOption> Options { get; private set; } = [];
    /// <summary>Described properties</summary>
    public ICollection<ProductSpecification> Specifications { get; private set; } = [];
    /// <summary>Pictures and files</summary>
    public ICollection<ProductMedia> Media { get; private set; } = [];
    /// <summary>Categories it is listed in</summary>
    public ICollection<ProductCategoryLink> Categories { get; private set; } = [];
    /// <summary>Tags it carries</summary>
    public ICollection<ProductTagLink> Tags { get; private set; } = [];
    /// <summary>Collections it is part of</summary>
    public ICollection<ProductCollectionLink> Collections { get; private set; } = [];
    /// <summary>Other products it points to</summary>
    public ICollection<ProductRelation> Relations { get; private set; } = [];

    private ProductItem()
    {
    }

    #region Lifecycle

    // Creation, text and the states a product goes through

    /// <summary>
    /// Creates a draft with its first variant
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="data">Data</param>
    /// <param name="firstVariant">First variant</param>
    /// <returns>The product</returns>
    public static ProductItem Create(
        Slug slug,
        ProductData data,
        VariantData firstVariant)
    {
        var product = new ProductItem
        {
            Id = Guid.CreateVersion7(),
            Slug = slug,
            Status = ProductStatus.Draft,
        };
        product.UpdateDetails(data);
        product.AddVariant(firstVariant);

        return product;
    }

    /// <summary>
    /// Replaces the description of the product
    /// </summary>
    /// <param name="data">Data</param>
    public void UpdateDetails(ProductData data)
    {
        Name = Guard.Required(
            data.Name,
            MaxNameLength,
            "Name");
        Kind = data.Kind;
        Summary = Guard.Optional(
            data.Summary,
            MaxSummaryLength,
            "Summary");
        Description = Guard.Optional(
            data.Description,
            MaxDescriptionLength,
            "Description");
        BrandId = data.BrandId;
        SortOrder = data.SortOrder;
        SeoTitle = Guard.Optional(
            data.SeoTitle,
            MaxSeoTitleLength,
            "SeoTitle");
        SeoDescription = Guard.Optional(
            data.SeoDescription,
            MaxSeoDescriptionLength,
            "SeoDescription");
        Translations = Common.Translations.Normalize(data.Translations);
    }

    /// <summary>
    /// Moves the product to another address
    /// </summary>
    /// <param name="slug">Slug</param>
    public void ChangeSlug(Slug slug) => Slug = slug;

    /// <summary>
    /// Highlights the product or stops doing so
    /// </summary>
    /// <param name="isFeatured">Is featured</param>
    public void Feature(bool isFeatured) => IsFeatured = isFeatured;

    /// <summary>
    /// Asks for the product to be approved
    /// </summary>
    public void SubmitForApproval()
    {
        if (Status != ProductStatus.Draft)
            throw ExceptionFactory.InvalidStatus("Only a draft can be submitted.");

        Status = ProductStatus.PendingApproval;
    }

    /// <summary>
    /// Offers the product to buyers
    /// </summary>
    /// <param name="now">Current time</param>
    public void Publish(DateTime now)
    {
        EnsureNotArchived();
        if (!Variants.Any(x => x.IsActive))
            throw ExceptionFactory.InvalidState("A product needs an active variant to be published.");

        Status = ProductStatus.Published;
        PublishedAt ??= now;
    }

    /// <summary>
    /// Takes the product off the catalog for now
    /// </summary>
    public void Hide()
    {
        EnsureNotArchived();
        Status = ProductStatus.Hidden;
    }

    /// <summary>
    /// Stops offering the product
    /// </summary>
    public void Archive() => Status = ProductStatus.Archived;

    /// <summary>
    /// Brings an archived product back as a draft
    /// </summary>
    public void Restore()
    {
        if (Status != ProductStatus.Archived)
            throw ExceptionFactory.InvalidStatus("Only an archived product can be restored.");

        Status = ProductStatus.Draft;
    }

    /// <summary>
    /// Removes the product from every list
    /// </summary>
    public void MarkDeleted()
    {
        if (IsDeleted) return;

        IsDeleted = true;
        // A removed product must not keep catalog entries from being deleted
        BrandId = null;
        Categories.Clear();
        Tags.Clear();
        Collections.Clear();
        Options.Clear();
        Specifications.Clear();
        Relations.Clear();
        foreach (var variant in Variants)
            variant.Detach();
        DeletedAt = DateTime.UtcNow;
    }

    #endregion

    #region Variants

    // What is priced and sold; exactly one variant is the default

    /// <summary>
    /// Adds a variant
    /// </summary>
    /// <param name="data">Data</param>
    /// <returns>The variant</returns>
    public ProductVariant AddVariant(VariantData data)
    {
        var nextOrder = Variants.Count == 0
            ? 0
            : Variants.Max(x => x.SortOrder) + 1;
        var variant = ProductVariant.Create(
            Id,
            data,
            nextOrder);
        EnsureFits(variant);

        variant.MarkDefault(Variants.Count == 0);
        Variants.Add(variant);

        return variant;
    }

    /// <summary>
    /// Replaces the details of a variant
    /// </summary>
    /// <param name="variantId">Variant id</param>
    /// <param name="data">Data</param>
    /// <returns>The variant</returns>
    public ProductVariant ChangeVariant(
        Guid variantId,
        VariantData data)
    {
        var variant = GetVariant(variantId);
        variant.Change(data);
        EnsureFits(variant);

        return variant;
    }

    /// <summary>
    /// Removes a variant; a product keeps at least one
    /// </summary>
    /// <param name="variantId">Variant id</param>
    public void RemoveVariant(Guid variantId)
    {
        var variant = GetVariant(variantId);
        if (Variants.Count == 1)
            throw ExceptionFactory.InvalidState("A product needs at least one variant.");

        Variants.Remove(variant);
        var orphanedMedia = Media
            .Where(x => x.VariantId == variantId)
            .ToList();
        foreach (var media in orphanedMedia)
            Media.Remove(media);

        if (!variant.IsDefault) return;

        Variants
            .OrderBy(x => x.SortOrder)
            .First()
            .MarkDefault(true);
    }

    /// <summary>
    /// Chooses the variant shown first
    /// </summary>
    /// <param name="variantId">Variant id</param>
    public void SetDefaultVariant(Guid variantId)
    {
        var chosen = GetVariant(variantId);
        foreach (var variant in Variants)
            variant.MarkDefault(variant == chosen);
    }

    /// <summary>
    /// Puts the variants in a new order
    /// </summary>
    /// <param name="variantIds">Every variant id, in order</param>
    public void ReorderVariants(IReadOnlyList<Guid> variantIds)
    {
        if (variantIds.Distinct().Count() != Variants.Count || variantIds.Count != Variants.Count)
            throw ExceptionFactory.InvalidState("Name every variant exactly once.");

        for (var i = 0; i < variantIds.Count; i++)
            GetVariant(variantIds[i]).MoveTo(i);
    }

    /// <summary>
    /// Replaces what a bundle variant consists of
    /// </summary>
    /// <param name="variantId">Variant id</param>
    /// <param name="items">Items</param>
    public void SetBundleItems(
        Guid variantId,
        IReadOnlyList<BundleItemData> items)
        => GetVariant(variantId).SetBundleItems(items);

    /// <summary>
    /// Reads a variant
    /// </summary>
    /// <param name="variantId">Variant id</param>
    /// <returns>The variant</returns>
    public ProductVariant GetVariant(Guid variantId)
        => Variants.FirstOrDefault(x => x.Id == variantId)
            ?? throw ExceptionFactory.EntityNotFound<ProductVariant>(variantId);

    #endregion

    #region Description

    // Choices, properties, pictures, grouping and links to other products

    /// <summary>
    /// Replaces the choices the variants differ in
    /// </summary>
    /// <param name="options">Options</param>
    public void SetOptions(IReadOnlyList<OptionData> options)
    {
        if (options.DistinctBy(x => x.OptionDefinitionId).Count() != options.Count)
            throw ExceptionFactory.Duplicate("A choice is listed twice.");

        var offered = options
            .SelectMany(x => x.ValueIds)
            .ToHashSet();
        if (Variants.Any(x => x.OptionValueIds.Any(id => !offered.Contains(id))))
            throw ExceptionFactory.InvalidState("A variant still uses a value that would be removed.");

        Options.Clear();
        for (var i = 0; i < options.Count; i++)
        {
            var option = ProductOption.Create(
                Id,
                options[i].OptionDefinitionId,
                options[i].ValueIds,
                i);
            Options.Add(option);
        }
    }

    /// <summary>
    /// Replaces the described properties
    /// </summary>
    /// <param name="specifications">Specifications</param>
    public void SetSpecifications(
        IReadOnlyList<SpecificationData> specifications)
    {
        if (specifications.DistinctBy(x => x.DefinitionId).Count() != specifications.Count)
            throw ExceptionFactory.Duplicate("A specification is listed twice.");

        Specifications.Clear();
        for (var i = 0; i < specifications.Count; i++)
        {
            var specification = ProductSpecification.Create(
                Id,
                specifications[i].DefinitionId,
                specifications[i].Value,
                i);
            Specifications.Add(specification);
        }
    }

    /// <summary>
    /// Replaces the gallery; the first entry represents the product unless one is marked
    /// </summary>
    /// <param name="media">Media</param>
    public void SetMedia(IReadOnlyList<MediaData> media)
    {
        if (media.Count(x => x.IsPrimary) > 1)
            throw ExceptionFactory.InvalidState("Only one picture can be the primary one.");
        if (media.Any(x => x.VariantId is { } id && Variants.All(v => v.Id != id)))
            throw ExceptionFactory.EntityNotFound("A picture names a variant of another product.");

        var primary = media.FirstOrDefault(x => x.IsPrimary) ?? media.FirstOrDefault();
        Media.Clear();
        for (var i = 0; i < media.Count; i++)
        {
            var entry = ProductMedia.Create(
                Id,
                media[i],
                ReferenceEquals(media[i], primary),
                i);
            Media.Add(entry);
        }
    }

    /// <summary>
    /// Replaces the categories
    /// </summary>
    /// <param name="categoryIds">Category ids</param>
    public void SetCategories(IReadOnlyCollection<Guid> categoryIds)
    {
        Categories.Clear();
        var distinctCategoryIds = categoryIds.Distinct();
        foreach (var categoryId in distinctCategoryIds)
            Categories.Add(ProductCategoryLink.Create(Id, categoryId));
    }

    /// <summary>
    /// Replaces the tags
    /// </summary>
    /// <param name="tagIds">Tag ids</param>
    public void SetTags(IReadOnlyCollection<Guid> tagIds)
    {
        Tags.Clear();
        var distinctTagIds = tagIds.Distinct();
        foreach (var tagId in distinctTagIds)
            Tags.Add(ProductTagLink.Create(Id, tagId));
    }

    /// <summary>
    /// Replaces the collections
    /// </summary>
    /// <param name="collectionIds">Collection ids</param>
    public void SetCollections(IReadOnlyCollection<Guid> collectionIds)
    {
        Collections.Clear();
        var distinctCollectionIds = collectionIds.Distinct();
        foreach (var collectionId in distinctCollectionIds)
            Collections.Add(ProductCollectionLink.Create(Id, collectionId));
    }

    /// <summary>
    /// Replaces the links to other products, in order of priority
    /// </summary>
    /// <param name="relations">Relations</param>
    public void SetRelations(IReadOnlyList<RelationData> relations)
    {
        if (relations.Any(x => x.TargetProductId == Id))
            throw ExceptionFactory.InvalidState("A product cannot be related to itself.");

        var distinct = relations
            .DistinctBy(x => (x.TargetProductId, x.Type))
            .ToList();
        Relations.Clear();
        for (var i = 0; i < distinct.Count; i++)
        {
            var relation = ProductRelation.Create(
                Id,
                distinct[i].TargetProductId,
                distinct[i].Type,
                i);
            Relations.Add(relation);
        }
    }

    #endregion

    /// <summary>
    /// Stops changes to an archived product
    /// </summary>
    private void EnsureNotArchived()
    {
        if (Status == ProductStatus.Archived)
            throw ExceptionFactory.InvalidStatus("The product is archived.");
    }

    /// <summary>
    /// Stops variants that clash with the choices or with other variants
    /// </summary>
    /// <param name="variant">Variant</param>
    private void EnsureFits(ProductVariant variant)
    {
        var offered = Options
            .SelectMany(x => x.ValueIds)
            .ToHashSet();
        if (variant.OptionValueIds.Any(x => !offered.Contains(x)))
            throw ExceptionFactory.InvalidState("The variant uses a value the product does not offer.");

        var usesTwoValuesOfOneChoice = Options.Any(o => o.ValueIds.Count(
            variant.OptionValueIds.Contains) > 1);
        if (usesTwoValuesOfOneChoice)
            throw ExceptionFactory.InvalidState("A variant takes one value of each choice.");

        var others = Variants
            .Where(x => x.Id != variant.Id)
            .ToList();
        if (others.Any(x => x.Sku == variant.Sku))
            throw ExceptionFactory.Duplicate($"The SKU '{variant.Sku}' is already used.");
        if (variant.OptionValueIds.Count > 0 && others.Any(x => HasSameValues(x, variant)))
            throw ExceptionFactory.Duplicate("Another variant has the same choices.");
    }

    /// <summary>
    /// Whether two choices offer the same values
    /// </summary>
    /// <param name="first">First</param>
    /// <param name="second">Second</param>
    /// <returns>True when equal</returns>
    private static bool HasSameValues(
        ProductVariant first,
        ProductVariant second)
        => first.OptionValueIds.ToHashSet().SetEquals(second.OptionValueIds);
}
