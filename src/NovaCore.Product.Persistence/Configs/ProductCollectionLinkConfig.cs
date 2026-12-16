namespace NovaCore.Product.Persistence.Configs;

public sealed class ProductCollectionLinkConfig : IEntityTypeConfiguration<ProductCollectionLink>
{
    public void Configure(EntityTypeBuilder<ProductCollectionLink> builder)
    {
        builder.ToTable("product_collection_links");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .HasOne<Collection>()
            .WithMany()
            .HasForeignKey(x => x.CollectionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.ProductId, x.CollectionId })
            .IsUnique();
    }
}
