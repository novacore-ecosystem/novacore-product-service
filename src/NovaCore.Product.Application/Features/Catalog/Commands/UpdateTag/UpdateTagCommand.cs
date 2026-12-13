namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateTag;

public sealed record UpdateTagCommand(
    Guid Id,
    string Name,
    string? Slug,
    string? Description,
    string? Color,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand;
