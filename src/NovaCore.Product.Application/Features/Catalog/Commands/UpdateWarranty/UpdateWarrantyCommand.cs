namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateWarranty;

public sealed record UpdateWarrantyCommand(
    Guid Id,
    string Name,
    string? Description,
    WarrantyType Type,
    int Duration,
    DurationUnit DurationUnit,
    int SortOrder,
    Dictionary<string, Translation>? Translations) : ICommand;
