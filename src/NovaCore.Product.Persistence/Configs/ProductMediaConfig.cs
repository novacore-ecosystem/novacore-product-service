namespace NovaCore.Product.Persistence.Configs;

public sealed class ProductMediaConfig : IEntityTypeConfiguration<ProductMedia>
{
    public void Configure(EntityTypeBuilder<ProductMedia> builder)
    {
        builder.ToTable("product_media");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Url)
            .HasMaxLength(2000)
            .IsRequired();

        builder
            .Property(x => x.ThumbnailUrl)
            .HasMaxLength(2000);

        builder
            .Property(x => x.Alt)
            .HasMaxLength(ProductMedia.MaxTextLength);

        builder
            .Property(x => x.Title)
            .HasMaxLength(ProductMedia.MaxTextLength);

        builder.HasIndex(x => x.ProductId);

        builder.ConfigureCommonFields();
    }
}
