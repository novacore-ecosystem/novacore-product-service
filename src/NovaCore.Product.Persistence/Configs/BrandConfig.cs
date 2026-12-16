namespace NovaCore.Product.Persistence.Configs;

public sealed class BrandConfig : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ConfigureEntry("brands");

        builder
            .Property(x => x.Slug)
            .HasSlugColumn();

        builder
            .Property(x => x.LogoUrl)
            .HasMaxLength(2000);

        builder
            .Property(x => x.Website)
            .HasMaxLength(2000);

        builder
            .Property(x => x.Country)
            .HasMaxLength(Brand.MaxCountryLength);

        builder
            .HasIndex(x => x.Slug)
            .IsUnique();
    }
}
