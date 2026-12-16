namespace NovaCore.Product.Persistence.Configs;

public sealed class SpecificationGroupConfig : IEntityTypeConfiguration<SpecificationGroup>
{
    public void Configure(EntityTypeBuilder<SpecificationGroup> builder)
    {
        builder.ConfigureEntry("specification_groups");

        builder
            .Property(x => x.Code)
            .HasCodeColumn();

        builder
            .HasIndex(x => x.Code)
            .IsUnique();
    }
}
