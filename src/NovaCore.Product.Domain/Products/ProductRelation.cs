using NovaCore.Product.Domain.Products.Enums;

namespace NovaCore.Product.Domain.Products;

public sealed class ProductRelation : BaseEntity<Guid>, IAuditable
{
    /// <summary>Product that points.</summary>
    public Guid ProductId { get; private set; }
    /// <summary>Product being pointed at.</summary>
    public Guid TargetProductId { get; private set; }
    /// <summary>How the two are related.</summary>
    public RelationType Type { get; private set; }
    /// <summary>Order among relations.</summary>
    public int Priority { get; private set; }

    private ProductRelation()
    {
    }

    internal static ProductRelation Create(
        Guid productId,
        Guid targetProductId,
        RelationType type,
        int priority)
        => new()
        {
            Id = Guid.CreateVersion7(),
            ProductId = productId,
            TargetProductId = targetProductId,
            Type = type,
            Priority = priority,
        };
}
