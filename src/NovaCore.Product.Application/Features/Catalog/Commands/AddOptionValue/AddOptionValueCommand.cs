using NovaCore.Product.Application.Features.Catalog.Commands.CreateOption;

namespace NovaCore.Product.Application.Features.Catalog.Commands.AddOptionValue;

public sealed record AddOptionValueCommand(
    Guid OptionId,
    OptionValueInput Value) : ICommand<Guid>;
