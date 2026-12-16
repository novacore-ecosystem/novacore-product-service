using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateSpecificationGroup;

public sealed class UpdateSpecificationGroupHandler(
    ICatalogStore catalogStore) : ICommandHandler<UpdateSpecificationGroupCommand>
{
    public async Task Handle(
        UpdateSpecificationGroupCommand request,
        CancellationToken ct = default)
    {
        var group = await catalogStore.FindAsync<SpecificationGroup>(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(SpecificationGroup), request.Id);

        group.Describe(
            request.Name,
            request.Description,
            request.SortOrder);
        group.Translate(request.Translations);
        await catalogStore.SaveAsync(ct);
    }
}
