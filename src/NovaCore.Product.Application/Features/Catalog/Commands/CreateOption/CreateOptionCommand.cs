namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateOption;

public sealed record CreateOptionCommand(
    string Code,
    string Name,
    string? Description,
    int SortOrder,
    Dictionary<string, Translation>? Translations,
    IReadOnlyList<OptionValueInput>? Values) : ICommand<Guid>;
