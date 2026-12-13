namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateOptionValue;

public sealed record UpdateOptionValueCommand(
    Guid OptionId,
    Guid ValueId,
    string Name,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand;
