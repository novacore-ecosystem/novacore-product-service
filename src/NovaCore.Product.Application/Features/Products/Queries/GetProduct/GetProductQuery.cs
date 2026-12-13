using NovaCore.Product.Application.Features.Products.DTOs;

namespace NovaCore.Product.Application.Features.Products.Queries.GetProduct;

public sealed record GetProductQuery(Guid Id) : IQuery<ProductDto>;
