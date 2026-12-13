namespace NovaCore.Product.Application.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    ProductData Product,
    string? Slug,
    decimal? Price,
    string? Currency,
    bool? TracksStock,
    VariantData? Variant) : ICommand<Guid>;
