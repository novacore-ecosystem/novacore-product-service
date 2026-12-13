using NovaCore.BuildingBlock.Persistence.Ef.DbContext;

namespace NovaCore.Product.Persistence.Engine;

public sealed class ProductDbContext(DbContextOptions<ProductDbContext> options)
    : DbContextBase(options)
{
    public DbSet<ProductItem> Products { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Brand> Brands { get; set; } = null!;
    public DbSet<Tag> Tags { get; set; } = null!;
    public DbSet<Collection> Collections { get; set; } = null!;
    public DbSet<OptionDefinition> OptionDefinitions { get; set; } = null!;
    public DbSet<SpecificationGroup> SpecificationGroups { get; set; } = null!;
    public DbSet<SpecificationDefinition> SpecificationDefinitions { get; set; } = null!;
    public DbSet<WarrantyPolicy> WarrantyPolicies { get; set; } = null!;
}
