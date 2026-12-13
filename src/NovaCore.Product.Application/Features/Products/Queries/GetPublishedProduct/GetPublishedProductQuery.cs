using NovaCore.Product.Application.Features.Products.DTOs;

namespace NovaCore.Product.Application.Features.Products.Queries.GetPublishedProduct;

public sealed record GetPublishedProductQuery(
    string Slug,
    string? Language) : IQuery<PublishedProductDto>;
