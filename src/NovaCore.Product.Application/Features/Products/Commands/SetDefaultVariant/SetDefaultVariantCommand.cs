namespace NovaCore.Product.Application.Features.Products.Commands.SetDefaultVariant;

public sealed record SetDefaultVariantCommand(
    Guid ProductId,
    Guid VariantId) : ICommand;
