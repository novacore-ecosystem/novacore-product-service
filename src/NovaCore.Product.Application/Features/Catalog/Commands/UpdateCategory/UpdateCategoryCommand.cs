namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateCategory;

public sealed record UpdateCategoryCommand(
    Guid Id,
    string Name,
    string? Slug,
    string? Description,
    Guid? ParentId,
    string? ImageUrl,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand;
