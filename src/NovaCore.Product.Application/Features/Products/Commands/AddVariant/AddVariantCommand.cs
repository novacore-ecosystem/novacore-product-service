namespace NovaCore.Product.Application.Features.Products.Commands.AddVariant;

public sealed record AddVariantCommand(
    Guid ProductId,
    VariantData Variant) : ICommand<Guid>;
