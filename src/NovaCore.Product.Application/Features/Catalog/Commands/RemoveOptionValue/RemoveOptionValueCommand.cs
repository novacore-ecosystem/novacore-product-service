namespace NovaCore.Product.Application.Features.Catalog.Commands.RemoveOptionValue;

public sealed record RemoveOptionValueCommand(
    Guid OptionId,
    Guid ValueId) : ICommand;
