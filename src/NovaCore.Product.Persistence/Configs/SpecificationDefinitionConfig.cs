namespace NovaCore.Product.Persistence.Configs;

public sealed class SpecificationDefinitionConfig : IEntityTypeConfiguration<SpecificationDefinition>
{
    public void Configure(EntityTypeBuilder<SpecificationDefinition> builder)
    {
        builder.ConfigureEntry("specification_definitions");

        builder
            .Property(x => x.Code)
            .HasCodeColumn();

        builder
            .Property(x => x.DataType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Unit)
            .HasMaxLength(SpecificationDefinition.MaxUnitLength);

        builder
            .HasOne<SpecificationGroup>()
            .WithMany()
            .HasForeignKey(x => x.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => x.Code)
            .IsUnique();
    }
}
