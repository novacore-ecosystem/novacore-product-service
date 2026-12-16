namespace NovaCore.Product.Persistence.Configs;

public sealed class WarrantyPolicyConfig : IEntityTypeConfiguration<WarrantyPolicy>
{
    public void Configure(EntityTypeBuilder<WarrantyPolicy> builder)
    {
        builder.ConfigureEntry("warranty_policies");

        builder
            .Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.DurationUnit)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();
    }
}
