namespace NovaCore.Product.Persistence.Configs;

public sealed class TagConfig : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ConfigureEntry("tags");

        builder
            .Property(x => x.Slug)
            .HasSlugColumn();

        builder
            .Property(x => x.Color)
            .HasMaxLength(Tag.MaxColorLength);

        builder
            .HasIndex(x => x.Slug)
            .IsUnique();
    }
}
