namespace NovaCore.Product.Persistence.Configs;

public sealed class ProductSpecificationConfig : IEntityTypeConfiguration<ProductSpecification>
{
    public void Configure(EntityTypeBuilder<ProductSpecification> builder)
    {
        builder.ToTable("product_specifications");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Value)
            .HasMaxLength(ProductSpecification.MaxValueLength)
            .IsRequired();

        builder
            .HasOne<SpecificationDefinition>()
            .WithMany()
            .HasForeignKey(x => x.DefinitionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.ProductId, x.DefinitionId })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
