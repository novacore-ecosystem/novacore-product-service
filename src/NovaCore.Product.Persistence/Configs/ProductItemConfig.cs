namespace NovaCore.Product.Persistence.Configs;

public sealed class ProductItemConfig : IEntityTypeConfiguration<ProductItem>
{
    public void Configure(EntityTypeBuilder<ProductItem> builder)
    {
        builder.ToTable("products");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasMaxLength(ProductItem.MaxNameLength)
            .IsRequired();

        builder
            .Property(x => x.Slug)
            .HasSlugColumn();

        builder
            .Property(x => x.Kind)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Summary)
            .HasMaxLength(ProductItem.MaxSummaryLength);

        builder
            .Property(x => x.Description)
            .HasMaxLength(ProductItem.MaxDescriptionLength);

        builder
            .Property(x => x.SeoTitle)
            .HasMaxLength(ProductItem.MaxSeoTitleLength);

        builder
            .Property(x => x.SeoDescription)
            .HasMaxLength(ProductItem.MaxSeoDescriptionLength);

        builder
            .Property(x => x.Translations)
            .HasJsonColumn();

        builder
            .HasOne<Brand>()
            .WithMany()
            .HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(x => x.Variants)
            .WithOne()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Options)
            .WithOne()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Specifications)
            .WithOne()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Media)
            .WithOne()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Categories)
            .WithOne()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Tags)
            .WithOne()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Collections)
            .WithOne()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Relations)
            .WithOne()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.Slug)
            .IsUnique()
            .HasFilter("is_deleted = false");
        builder.HasIndex(x => new { x.Status, x.SortOrder });
        builder.HasIndex(x => x.BrandId);

        builder.ConfigureCommonFields();
    }
}
