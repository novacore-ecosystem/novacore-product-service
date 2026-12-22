namespace NovaCore.Product.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service
/// </summary>
public static class ProductPermissions
{
    public static class Catalog
    {
        /// <summary>Read categories, brands, tags, collections and definitions</summary>
        public const string View = "product-service:catalogs:view";
        /// <summary>Change categories, brands, tags, collections and definitions</summary>
        public const string Manage = "product-service:catalogs:manage";
    }

    public static class Product
    {
        /// <summary>Read products in any state, including costs</summary>
        public const string View = "product-service:products:view";
        /// <summary>Write, price, classify, archive and delete products</summary>
        public const string Manage = "product-service:products:manage";
        /// <summary>Publish and hide products</summary>
        public const string Publish = "product-service:products:publish";
    }

    public static class DeadLetter
    {
        /// <summary>Read events that kept failing</summary>
        public const string View = "product-service:dead-letters:view";
        /// <summary>Run failed events again</summary>
        public const string Manage = "product-service:dead-letters:manage";
    }
}
