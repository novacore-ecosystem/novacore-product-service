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
        /// <summary>Create</summary>
        public const string Create = "product-service:catalogs:create";
        /// <summary>Change</summary>
        public const string Update = "product-service:catalogs:update";
        /// <summary>Delete</summary>
        public const string Delete = "product-service:catalogs:delete";
    }

    public static class Product
    {
        /// <summary>Read products in any state, including costs</summary>
        public const string View = "product-service:products:view";
        /// <summary>Create</summary>
        public const string Create = "product-service:products:create";
        /// <summary>Change</summary>
        public const string Update = "product-service:products:update";
        /// <summary>Delete</summary>
        public const string Delete = "product-service:products:delete";
        /// <summary>Archive and restore</summary>
        public const string Archive = "product-service:products:archive";
        /// <summary>Submit for review</summary>
        public const string Submit = "product-service:products:submit";
        /// <summary>Rebuild the search index</summary>
        public const string Reindex = "product-service:products:reindex";
        /// <summary>Publish and hide products</summary>
        public const string Publish = "product-service:products:publish";
    }

    public static class DeadLetter
    {
        /// <summary>Read events that kept failing</summary>
        public const string View = "product-service:dead-letters:view";
        /// <summary>Run failed events again</summary>
        public const string Retry = "product-service:dead-letters:retry";
    }
}
