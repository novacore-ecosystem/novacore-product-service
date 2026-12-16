namespace NovaCore.Product.Domain.Products;

public sealed class ProductSpecification : BaseEntity<Guid>, IAuditable
{
    /// <summary>Longest value</summary>
    public const int MaxValueLength = 1000;

    /// <summary>Product being described</summary>
    public Guid ProductId { get; private set; }
    /// <summary>What is being said</summary>
    public Guid DefinitionId { get; private set; }
    /// <summary>The value</summary>
    public string Value { get; private set; } = string.Empty;
    /// <summary>Order in the list</summary>
    public int SortOrder { get; private set; }

    private ProductSpecification()
    {
    }

    /// <summary>
    /// Creates a specification value
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="definitionId">Definition id</param>
    /// <param name="value">Value</param>
    /// <param name="sortOrder">Sort order</param>
    /// <returns>The value</returns>
    internal static ProductSpecification Create(
        Guid productId,
        Guid definitionId,
        string value,
        int sortOrder)
        => new()
        {
            Id = Guid.CreateVersion7(),
            ProductId = productId,
            DefinitionId = definitionId,
            Value = Guard.Required(
                value,
                MaxValueLength,
                "Value"),
            SortOrder = sortOrder,
        };
}
