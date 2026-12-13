namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateOption;

public sealed record OptionValueInput(
    string Code,
    string Name,
    int SortOrder,
    Dictionary<string, Translation>? Translations);
