namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateSpecificationGroup;

public sealed record CreateSpecificationGroupCommand(
    string Code,
    string Name,
    string? Description,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand<Guid>;
