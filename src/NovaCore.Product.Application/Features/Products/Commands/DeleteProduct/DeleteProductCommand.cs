namespace NovaCore.Product.Application.Features.Products.Commands.DeleteProduct;

public sealed record DeleteProductCommand(
    Guid Id) : ICommand;
