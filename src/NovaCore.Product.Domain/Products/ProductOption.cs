namespace NovaCore.Product.Domain.Products;

public sealed class ProductOption : BaseEntity<Guid>, IAuditable
{
    /// <summary>Product that offers the choice.</summary>
    public Guid ProductId { get; private set; }
    /// <summary>Choice being offered.</summary>
    public Guid OptionDefinitionId { get; private set; }
    /// <summary>Values offered for it.</summary>
    public List<Guid> ValueIds { get; private set; } = [];
    /// <summary>Order of the choices.</summary>
    public int SortOrder { get; private set; }

    private ProductOption()
    {
    }

    internal static ProductOption Create(
        Guid productId,
        Guid optionDefinitionId,
        IEnumerable<Guid> valueIds,
        int sortOrder)
        => new()
        {
            Id = Guid.CreateVersion7(),
            ProductId = productId,
            OptionDefinitionId = optionDefinitionId,
            ValueIds = [.. valueIds.Distinct()],
            SortOrder = sortOrder,
        };
}
