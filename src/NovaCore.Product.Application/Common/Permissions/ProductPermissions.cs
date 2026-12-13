namespace NovaCore.Product.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service.
/// </summary>
public static class ProductPermissions
{
    public static class Catalog
    {
        /// <summary>Read categories, brands, tags, collections and definitions.</summary>
        public const string View = "product-catalog:view";
        /// <summary>Change categories, brands, tags, collections and definitions.</summary>
        public const string Manage = "product-catalog:manage";
    }

    public static class Product
    {
        /// <summary>Read products in any state, including costs.</summary>
        public const string View = "product:view";
        /// <summary>Write, price, classify, archive and delete products.</summary>
        public const string Manage = "product:manage";
        /// <summary>Publish and hide products.</summary>
        public const string Publish = "product:publish";
    }

    public static class DeadLetter
    {
        /// <summary>Read events that kept failing.</summary>
        public const string View = "product-dead-letter:view";
        /// <summary>Run failed events again.</summary>
        public const string Manage = "product-dead-letter:manage";
    }
}
