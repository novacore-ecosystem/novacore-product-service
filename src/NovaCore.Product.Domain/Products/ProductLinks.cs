namespace NovaCore.Product.Domain.Products;

public sealed class ProductCategoryLink : BaseEntity<Guid>
{
    /// <summary>Product.</summary>
    public Guid ProductId { get; private set; }
    /// <summary>Category it is listed in.</summary>
    public Guid CategoryId { get; private set; }

    private ProductCategoryLink()
    {
    }

    internal static ProductCategoryLink Create(
        Guid productId,
        Guid categoryId)
        => new()
        {
            Id = Guid.CreateVersion7(),
            ProductId = productId,
            CategoryId = categoryId,
        };
}

public sealed class ProductTagLink : BaseEntity<Guid>
{
    /// <summary>Product.</summary>
    public Guid ProductId { get; private set; }
    /// <summary>Tag it carries.</summary>
    public Guid TagId { get; private set; }

    private ProductTagLink()
    {
    }

    internal static ProductTagLink Create(
        Guid productId,
        Guid tagId)
        => new()
        {
            Id = Guid.CreateVersion7(),
            ProductId = productId,
            TagId = tagId,
        };
}

public sealed class ProductCollectionLink : BaseEntity<Guid>
{
    /// <summary>Product.</summary>
    public Guid ProductId { get; private set; }
    /// <summary>Collection it is part of.</summary>
    public Guid CollectionId { get; private set; }

    private ProductCollectionLink()
    {
    }

    internal static ProductCollectionLink Create(
        Guid productId,
        Guid collectionId)
        => new()
        {
            Id = Guid.CreateVersion7(),
            ProductId = productId,
            CollectionId = collectionId,
        };
}
