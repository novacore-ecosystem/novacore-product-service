using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateWarranty;

public sealed class CreateWarrantyHandler(
    ICatalogStore catalogStore) : ICommandHandler<CreateWarrantyCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateWarrantyCommand request,
        CancellationToken ct = default)
    {
        var warranty = WarrantyPolicy.Create(
            request.Name,
            request.Description,
            request.SortOrder);
        warranty.Cover(
            request.Type,
            request.Duration,
            request.DurationUnit);
        warranty.Translate(request.Translations);
        await catalogStore.AddAsync(warranty, ct);

        return warranty.Id;
    }
}
