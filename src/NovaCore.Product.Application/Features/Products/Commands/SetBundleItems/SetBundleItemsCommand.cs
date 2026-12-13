namespace NovaCore.Product.Application.Features.Products.Commands.SetBundleItems;

public sealed record SetBundleItemsCommand(
    Guid ProductId,
    Guid VariantId,
    IReadOnlyList<BundleLineInput> Items) : ICommand;
