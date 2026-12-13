namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateSpecification;

public sealed record UpdateSpecificationCommand(
    Guid Id,
    Guid GroupId,
    string Name,
    string? Description,
    string? Unit,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand;
