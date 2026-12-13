namespace NovaCore.Product.Application.Features.Products.Commands.SubmitProduct;

public sealed record SubmitProductCommand(
    Guid Id) : ICommand;
