namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateBrand;

public sealed record CreateBrandCommand(
    string Name,
    string? Slug,
    string? Description,
    string? LogoUrl,
    string? Website,
    string? Country,
    bool IsFeatured,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand<Guid>;
