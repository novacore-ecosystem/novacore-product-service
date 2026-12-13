using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

using NovaCore.Product.Domain.Products;
using NovaCore.Product.Persistence.Engine;

namespace NovaCore.Product.UnitTests.Persistence;

public class ModelTests
{
    [Fact]
    public void Removed_products_are_filtered_out()
    {
        var entity = BuildModel().FindEntityType(typeof(ProductItem))!;

        entity.GetDeclaredQueryFilters().ShouldNotBeEmpty();
    }

    [Fact]
    public void The_model_matches_the_migrations()
    {
        using var context = new ProductDbContextFactory().CreateDbContext([]);

        context.Database.HasPendingModelChanges().ShouldBeFalse();
    }

    private static IModel BuildModel()
    {
        using var context = new ProductDbContextFactory().CreateDbContext([]);

        return context.Model;
    }
}
