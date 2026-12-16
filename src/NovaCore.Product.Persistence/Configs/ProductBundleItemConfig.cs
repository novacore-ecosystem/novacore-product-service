namespace NovaCore.Product.Persistence.Configs;

public sealed class ProductBundleItemConfig : IEntityTypeConfiguration<ProductBundleItem>
{
    public void Configure(EntityTypeBuilder<ProductBundleItem> builder)
    {
        builder.ToTable("product_bundle_items");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Note)
            .HasMaxLength(ProductVariant.MaxNoteLength);

        builder
            .HasOne<ProductVariant>()
            .WithMany()
            .HasForeignKey(x => x.ComponentVariantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.VariantId, x.ComponentVariantId })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
