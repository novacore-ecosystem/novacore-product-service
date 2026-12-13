namespace NovaCore.Product.Application.Features.Products.Commands.RestoreProduct;

public sealed record RestoreProductCommand(
    Guid Id) : ICommand;
