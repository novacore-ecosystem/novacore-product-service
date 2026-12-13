namespace NovaCore.Product.Application.Features.Products.Commands.RemoveVariant;

public sealed record RemoveVariantCommand(
    Guid ProductId,
    Guid VariantId) : ICommand;
