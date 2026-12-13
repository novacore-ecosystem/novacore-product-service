using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Catalog.Common;

namespace NovaCore.Product.Application.Features.Catalog.Commands.SetCatalogActive;

public sealed class SetCatalogActiveHandler(
    ICatalogStore catalogStore) : ICommandHandler<SetCatalogActiveCommand>
{
    public async Task Handle(
        SetCatalogActiveCommand request,
        CancellationToken ct = default)
    {
        var entry = await catalogStore.FindAsync(
            request.Kind,
            request.Id,
            ct);

        entry.SetActive(request.IsActive);
        await catalogStore.SaveAsync(ct);
    }
}
