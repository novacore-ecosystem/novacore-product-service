namespace NovaCore.Product.Application.Features.Products.Commands.SetProductOptions;

public sealed record SetProductOptionsCommand(
    Guid ProductId,
    IReadOnlyList<OptionData> Options) : ICommand;
