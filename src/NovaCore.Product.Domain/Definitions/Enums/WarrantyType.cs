namespace NovaCore.Product.Domain.Definitions.Enums;

public enum WarrantyType : byte
{
    /// <summary>Given by the maker.</summary>
    Manufacturer = 1,
    /// <summary>Given by the seller.</summary>
    Seller = 2,
    /// <summary>Given by the distributor.</summary>
    Distributor = 3,
    /// <summary>Bought on top.</summary>
    Extended = 4,
}
