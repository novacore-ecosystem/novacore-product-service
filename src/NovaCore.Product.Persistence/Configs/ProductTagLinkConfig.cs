namespace NovaCore.Product.Persistence.Configs;

public sealed class ProductTagLinkConfig : IEntityTypeConfiguration<ProductTagLink>
{
    public void Configure(EntityTypeBuilder<ProductTagLink> builder)
    {
        builder.ToTable("product_tag_links");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .HasOne<Tag>()
            .WithMany()
            .HasForeignKey(x => x.TagId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.ProductId, x.TagId })
            .IsUnique();
    }
}
