namespace NovaCore.Product.Application.Features.Products.Commands.ReorderVariants;

public sealed record ReorderVariantsCommand(
    Guid ProductId,
    IReadOnlyList<Guid> VariantIds) : ICommand;
