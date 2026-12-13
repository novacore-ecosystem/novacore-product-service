namespace NovaCore.Product.Domain.Products.Enums;

public enum ProductStatus : byte
{
    /// <summary>Being prepared.</summary>
    Draft = 1,
    /// <summary>Waiting to be approved.</summary>
    PendingApproval = 2,
    /// <summary>Offered to buyers.</summary>
    Published = 3,
    /// <summary>Taken off the catalog for now.</summary>
    Hidden = 4,
    /// <summary>No longer offered.</summary>
    Archived = 5,
}
