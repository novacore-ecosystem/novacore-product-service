namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateWarranty;

public sealed record CreateWarrantyCommand(
    string Name,
    string? Description,
    WarrantyType Type,
    int Duration,
    DurationUnit DurationUnit,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand<Guid>;
