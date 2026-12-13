namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateCollection;

public sealed record UpdateCollectionCommand(
    Guid Id,
    string Name,
    string? Slug,
    string? Description,
    string? BannerUrl,
    DateTime? StartAt,
    DateTime? EndAt,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand;
