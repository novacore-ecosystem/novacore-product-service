namespace NovaCore.Product.Persistence.Configs;

public sealed class ProductRelationConfig : IEntityTypeConfiguration<ProductRelation>
{
    public void Configure(EntityTypeBuilder<ProductRelation> builder)
    {
        builder.ToTable("product_relations");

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
            .HasOne<ProductItem>()
            .WithMany()
            .HasForeignKey(x => x.TargetProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => new { x.ProductId, x.TargetProductId, x.Type })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
