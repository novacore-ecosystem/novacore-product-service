namespace NovaCore.Product.Application.Features.Products.Commands.SetProductCategories;

public sealed record SetProductCategoriesCommand(
    Guid ProductId,
    IReadOnlyList<Guid> CategoryIds) : ICommand;
