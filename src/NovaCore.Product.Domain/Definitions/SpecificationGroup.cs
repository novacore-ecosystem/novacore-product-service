using NovaCore.Product.Domain.Catalog;

namespace NovaCore.Product.Domain.Definitions;

public sealed class SpecificationGroup : CatalogEntry
{
    /// <summary>Stable key of the group.</summary>
    public Code Code { get; private set; } = null!;

    private SpecificationGroup()
    {
    }

    /// <summary>
    /// Creates an active group.
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The group</returns>
    public static SpecificationGroup Create(
        Code code,
        string name,
        string? description = null,
        int sortOrder = 0)
    {
        var group = new SpecificationGroup
        {
            Id = Guid.CreateVersion7(),
            Code = code,
        };
        group.Describe(
            name,
            description,
            sortOrder);

        return group;
    }
}
