namespace NovaCore.Product.Persistence.Configs;

internal static class CatalogEntryConfig
{
    /// <summary>
    /// Maps what every catalog entry has
    /// </summary>
    /// <param name="builder">Builder</param>
    /// <param name="table">Table name</param>
    internal static void ConfigureEntry<TEntry>(
        this EntityTypeBuilder<TEntry> builder,
        string table)
        where TEntry : CatalogEntry
    {
        builder.ToTable(table);

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasMaxLength(CatalogEntry.MaxNameLength)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(CatalogEntry.MaxDescriptionLength);

        builder
            .Property(x => x.Translations)
            .HasJsonColumn();

        builder.ConfigureCommonFields();
    }

    /// <summary>
    /// Maps a unique address
    /// </summary>
    /// <param name="property">Property</param>
    /// <returns>The same property</returns>
    internal static PropertyBuilder<CatalogSlug> HasSlugColumn(
        this PropertyBuilder<CatalogSlug> property)
    {
        property
            .HasConversion(
                x => x.Value,
                x => CatalogSlug.Create(x))
            .HasMaxLength(CatalogSlug.MaxLength)
            .IsRequired();

        return property;
    }

    /// <summary>
    /// Maps a unique address
    /// </summary>
    /// <param name="property">Property</param>
    /// <returns>The same property</returns>
    internal static PropertyBuilder<ProductSlug> HasSlugColumn(
        this PropertyBuilder<ProductSlug> property)
    {
        property
            .HasConversion(
                x => x.Value,
                x => ProductSlug.Create(x))
            .HasMaxLength(ProductSlug.MaxLength)
            .IsRequired();

        return property;
    }

    /// <summary>
    /// Maps a stable key
    /// </summary>
    /// <param name="property">Property</param>
    /// <returns>The same property</returns>
    internal static PropertyBuilder<Code> HasCodeColumn(
        this PropertyBuilder<Code> property)
    {
        property
            .HasConversion(
                x => x.Value,
                x => Code.Create(x))
            .HasMaxLength(Code.MaxLength)
            .IsRequired();

        return property;
    }
}
