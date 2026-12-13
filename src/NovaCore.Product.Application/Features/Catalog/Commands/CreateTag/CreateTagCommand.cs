namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateTag;

public sealed record CreateTagCommand(
    string Name,
    string? Slug,
    string? Description,
    string? Color,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand<Guid>;
