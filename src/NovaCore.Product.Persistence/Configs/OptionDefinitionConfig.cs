namespace NovaCore.Product.Persistence.Configs;

public sealed class OptionDefinitionConfig : IEntityTypeConfiguration<OptionDefinition>
{
    public void Configure(EntityTypeBuilder<OptionDefinition> builder)
    {
        builder.ConfigureEntry("option_definitions");

        builder
            .Property(x => x.Code)
            .HasCodeColumn();

        builder
            .HasMany(x => x.Values)
            .WithOne()
            .HasForeignKey(x => x.OptionDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Navigation(x => x.Values)
            .AutoInclude();

        builder
            .HasIndex(x => x.Code)
            .IsUnique();
    }
}
