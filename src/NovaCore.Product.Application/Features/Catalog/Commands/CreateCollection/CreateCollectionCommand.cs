namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateCollection;

public sealed record CreateCollectionCommand(
    string Name,
    string? Slug,
    string? Description,
    string? BannerUrl,
    DateTime? StartAt,
    DateTime? EndAt,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand<Guid>;
