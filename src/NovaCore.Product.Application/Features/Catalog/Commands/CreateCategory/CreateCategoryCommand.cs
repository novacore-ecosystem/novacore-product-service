namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateCategory;

public sealed record CreateCategoryCommand(
    string Name,
    string? Slug,
    string? Description,
    Guid? ParentId,
    string? ImageUrl,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand<Guid>;
