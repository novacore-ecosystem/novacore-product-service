namespace NovaCore.Product.Persistence.Configs;

public sealed class ProductVariantConfig : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("product_variants");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasMaxLength(ProductVariant.MaxNameLength)
            .IsRequired();

        builder
            .Property(x => x.Sku)
            .HasMaxLength(ProductVariant.MaxIdentifierLength)
            .IsRequired();

        builder
            .Property(x => x.Barcode)
            .HasMaxLength(ProductVariant.MaxIdentifierLength);

        builder
            .Property(x => x.Gtin)
            .HasMaxLength(ProductVariant.MaxIdentifierLength);

        builder
            .Property(x => x.Mpn)
            .HasMaxLength(ProductVariant.MaxIdentifierLength);

        builder
            .Property(x => x.Price)
            .HasPrecision(18, 2);

        builder
            .Property(x => x.CompareAtPrice)
            .HasPrecision(18, 2);

        builder
            .Property(x => x.Cost)
            .HasPrecision(18, 2);

        builder
            .Property(x => x.Currency)
            .HasMaxLength(ProductVariant.CurrencyLength)
            .IsRequired();

        builder
            .Property(x => x.Shipping)
            .HasJsonColumn();

        builder
            .Property(x => x.Translations)
            .HasJsonColumn();

        builder.Ignore(x => x.IsBundle);

        builder
            .HasOne<WarrantyPolicy>()
            .WithMany()
            .HasForeignKey(x => x.WarrantyPolicyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(x => x.BundleItems)
            .WithOne()
            .HasForeignKey(x => x.VariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.Sku)
            .IsUnique();
        builder.HasIndex(x => x.ProductId);
        builder.HasIndex(x => x.Barcode);

        builder.ConfigureCommonFields();
    }
}
