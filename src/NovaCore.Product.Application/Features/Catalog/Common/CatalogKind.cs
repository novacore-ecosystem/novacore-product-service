namespace NovaCore.Product.Application.Features.Catalog.Common;

public enum CatalogKind
{
    /// <summary>Category.</summary>
    Categories = 1,
    /// <summary>Brand.</summary>
    Brands,
    /// <summary>Tag.</summary>
    Tags,
    /// <summary>Collection.</summary>
    Collections,
    /// <summary>Choice variants differ in.</summary>
    Options,
    /// <summary>Group of properties.</summary>
    SpecificationGroups,
    /// <summary>Property of a product.</summary>
    Specifications,
    /// <summary>Warranty terms.</summary>
    Warranties,
}
