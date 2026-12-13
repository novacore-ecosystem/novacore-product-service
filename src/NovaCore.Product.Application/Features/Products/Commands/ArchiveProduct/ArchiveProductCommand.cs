namespace NovaCore.Product.Application.Features.Products.Commands.ArchiveProduct;

public sealed record ArchiveProductCommand(
    Guid Id) : ICommand;
