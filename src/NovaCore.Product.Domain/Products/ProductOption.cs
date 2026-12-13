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

    /// <summary>
    /// Creates an option of a product.
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="optionDefinitionId">Option definition id</param>
    /// <param name="valueIds">Value ids</param>
    /// <param name="sortOrder">Sort order</param>
    /// <returns>The option</returns>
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
