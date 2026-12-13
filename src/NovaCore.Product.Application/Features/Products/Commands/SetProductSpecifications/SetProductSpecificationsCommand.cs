namespace NovaCore.Product.Application.Features.Products.Commands.SetProductSpecifications;

public sealed record SetProductSpecificationsCommand(
    Guid ProductId,
    IReadOnlyList<SpecificationData> Specifications) : ICommand;
