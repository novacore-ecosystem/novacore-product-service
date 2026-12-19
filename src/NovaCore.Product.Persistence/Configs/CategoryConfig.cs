namespace NovaCore.Product.Persistence.Configs;

public sealed class CategoryConfig : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ConfigureEntry("categories");

        builder
            .Property(x => x.Slug)
            .HasSlugColumn();

        builder
            .Property(x => x.ImageUrl)
            .HasMaxLength(2000);

        builder
            .HasOne<Category>()
            .WithMany()
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => x.Slug)
            .IsUnique();
    }
}
