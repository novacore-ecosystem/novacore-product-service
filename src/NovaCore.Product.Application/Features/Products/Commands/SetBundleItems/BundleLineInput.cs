namespace NovaCore.Product.Application.Features.Products.Commands.SetBundleItems;

public sealed record BundleLineInput(
    Guid VariantId,
    int Quantity,
    string? Note = null);
