namespace NovaCore.Product.Persistence.Configs;

public sealed class WarrantyPolicyConfig : IEntityTypeConfiguration<WarrantyPolicy>
{
    public void Configure(EntityTypeBuilder<WarrantyPolicy> builder)
    {
        builder.ConfigureEntry("warranty_policies");

        builder
            .Property(x => x.Type)
            .IsRequired();

        builder
            .Property(x => x.DurationUnit)
            .IsRequired();
    }
}
