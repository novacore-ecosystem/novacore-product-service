namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateBrand;

public sealed record UpdateBrandCommand(
    Guid Id,
    string Name,
    string? Slug,
    string? Description,
    string? LogoUrl,
    string? Website,
    string? Country,
    bool IsFeatured,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand;
