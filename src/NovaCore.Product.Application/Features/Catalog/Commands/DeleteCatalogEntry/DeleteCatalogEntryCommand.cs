using NovaCore.Product.Application.Features.Catalog.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.DeleteCatalogEntry;

public sealed record DeleteCatalogEntryCommand(
    CatalogKind Kind,
    Guid Id) : ICommand;
