namespace NovaCore.Product.Application.Features.Products.Commands.HideProduct;

public sealed record HideProductCommand(
    Guid Id) : ICommand;
