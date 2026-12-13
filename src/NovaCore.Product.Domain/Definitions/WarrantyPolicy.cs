using NovaCore.Product.Domain.Catalog;
using NovaCore.Product.Domain.Definitions.Enums;

namespace NovaCore.Product.Domain.Definitions;

public sealed class WarrantyPolicy : CatalogEntry
{
    /// <summary>Who stands behind it.</summary>
    public WarrantyType Type { get; private set; }
    /// <summary>How long it lasts, in units.</summary>
    public int Duration { get; private set; }
    /// <summary>Unit of the duration.</summary>
    public DurationUnit DurationUnit { get; private set; }

    private WarrantyPolicy()
    {
    }

    #region Definition

    // Terms offered with a sellable variant.

    /// <summary>
    /// Creates an active policy.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Terms</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The policy</returns>
    public static WarrantyPolicy Create(
        string name,
        string? description = null,
        int sortOrder = 0)
    {
        var policy = new WarrantyPolicy
        {
            Id = Guid.CreateVersion7(),
        };
        policy.Describe(
            name,
            description,
            sortOrder);

        return policy;
    }

    /// <summary>
    /// Sets who covers it and for how long.
    /// </summary>
    /// <param name="type">Type</param>
    /// <param name="duration">Duration</param>
    /// <param name="unit">Unit</param>
    public void Cover(
        WarrantyType type,
        int duration,
        DurationUnit unit)
    {
        if (duration <= 0)
            throw ExceptionFactory.InvalidRange("The warranty must last at least one unit.");

        Type = type;
        Duration = duration;
        DurationUnit = unit;
    }

    #endregion
}
