namespace NovaCore.Product.Application.Features.Products.Commands.UpdateVariant;

public sealed record UpdateVariantCommand(
    Guid ProductId,
    Guid VariantId,
    VariantData Variant) : ICommand;
