namespace NovaCore.Product.Persistence.Configs;

public sealed class OptionValueDefinitionConfig : IEntityTypeConfiguration<OptionValueDefinition>
{
    public void Configure(EntityTypeBuilder<OptionValueDefinition> builder)
    {
        builder.ToTable("option_value_definitions");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Code)
            .HasCodeColumn();

        builder
            .Property(x => x.Name)
            .HasMaxLength(CatalogEntry.MaxNameLength)
            .IsRequired();

        builder
            .Property(x => x.Translations)
            .HasJsonColumn();

        builder
            .HasIndex(x => new { x.OptionDefinitionId, x.Code })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
