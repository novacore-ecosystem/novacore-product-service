namespace NovaCore.Product.Persistence.Configs;

public sealed class CollectionConfig : IEntityTypeConfiguration<Collection>
{
    public void Configure(EntityTypeBuilder<Collection> builder)
    {
        builder.ConfigureEntry("collections");

        builder
            .Property(x => x.Slug)
            .HasSlugColumn();

        builder
            .Property(x => x.BannerUrl)
            .HasMaxLength(2000);

        builder
            .HasIndex(x => x.Slug)
            .IsUnique();
    }
}
