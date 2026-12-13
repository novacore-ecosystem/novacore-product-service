namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateOption;

public sealed record UpdateOptionCommand(
    Guid Id,
    string Name,
    string? Description,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand;
