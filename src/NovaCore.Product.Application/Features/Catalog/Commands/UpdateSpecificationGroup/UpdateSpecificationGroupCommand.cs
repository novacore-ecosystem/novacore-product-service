namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateSpecificationGroup;

public sealed record UpdateSpecificationGroupCommand(
    Guid Id,
    string Name,
    string? Description,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand;
