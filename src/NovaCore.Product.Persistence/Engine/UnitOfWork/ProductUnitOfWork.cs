using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;

namespace NovaCore.Product.Persistence.Engine.UnitOfWork;

public sealed class ProductUnitOfWork(ProductDbContext context)
    : PostgreSqlUnitOfWork<ProductDbContext>(context), IUnitOfWork
{
}
