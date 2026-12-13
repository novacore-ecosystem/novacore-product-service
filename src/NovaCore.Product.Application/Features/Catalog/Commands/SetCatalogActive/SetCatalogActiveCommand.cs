using NovaCore.Product.Application.Features.Catalog.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.SetCatalogActive;

public sealed record SetCatalogActiveCommand(
    CatalogKind Kind,
    Guid Id,
    bool IsActive) : ICommand;
