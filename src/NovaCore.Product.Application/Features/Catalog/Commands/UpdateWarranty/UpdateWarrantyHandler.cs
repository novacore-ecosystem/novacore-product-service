using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateWarranty;

public sealed class UpdateWarrantyHandler(
    ICatalogStore catalogStore) : ICommandHandler<UpdateWarrantyCommand>
{
    public async Task Handle(
        UpdateWarrantyCommand request,
        CancellationToken ct = default)
    {
        var warranty = await catalogStore.FindAsync<WarrantyPolicy>(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(WarrantyPolicy), request.Id);

        warranty.Describe(
            request.Name,
            request.Description,
            request.SortOrder);
        warranty.Cover(
            request.Type,
            request.Duration,
            request.DurationUnit);
        warranty.Translate(request.Translations);
        await catalogStore.SaveAsync(ct);
    }
}
