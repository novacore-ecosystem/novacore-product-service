using NovaCore.Product.Persistence.Engine;

namespace NovaCore.Product.Persistence.Contexts.Products.Repositories;

public sealed class ProductItemRepo(ProductDbContext context)
    : ProductBaseRepository<ProductItem>(context), IProductItemRepository
{
}
