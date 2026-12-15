using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Catalog.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.DeleteCatalogEntry;

public sealed class DeleteCatalogEntryHandler(
    ICatalogStore catalogStore) : ICommandHandler<DeleteCatalogEntryCommand>
{
    public async Task Handle(
        DeleteCatalogEntryCommand request,
        CancellationToken ct = default)
    {
        var entry = await catalogStore.FindAsync(
            request.Kind,
            request.Id,
            ct);
        var isUsed = await catalogStore.IsUsedAsync(entry, ct);
        if (isUsed)
            throw new ConflictException($"'{entry.Name}' is in use; deactivate it instead.");

        await catalogStore.RemoveAsync(entry, ct);
    }
}
