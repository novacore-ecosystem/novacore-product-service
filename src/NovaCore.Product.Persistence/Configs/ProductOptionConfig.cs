namespace NovaCore.Product.Persistence.Configs;

public sealed class ProductOptionConfig : IEntityTypeConfiguration<ProductOption>
{
    public void Configure(EntityTypeBuilder<ProductOption> builder)
    {
        builder.ToTable("product_options");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .HasOne<OptionDefinition>()
            .WithMany()
            .HasForeignKey(x => x.OptionDefinitionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.ProductId, x.OptionDefinitionId })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
