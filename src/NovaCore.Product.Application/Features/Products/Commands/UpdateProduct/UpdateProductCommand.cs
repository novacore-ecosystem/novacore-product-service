namespace NovaCore.Product.Application.Features.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    ProductData Product,
    string? Slug,
    bool IsFeatured) : ICommand;
