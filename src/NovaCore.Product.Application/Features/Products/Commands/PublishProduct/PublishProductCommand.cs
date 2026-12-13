namespace NovaCore.Product.Application.Features.Products.Commands.PublishProduct;

public sealed record PublishProductCommand(
    Guid Id) : ICommand;
