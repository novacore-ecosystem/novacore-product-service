using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateSpecification;

public sealed class UpdateSpecificationHandler(
    ICatalogStore catalogStore) : ICommandHandler<UpdateSpecificationCommand>
{
    public async Task Handle(
        UpdateSpecificationCommand request,
        CancellationToken ct = default)
    {
        var specification = await catalogStore.FindAsync<SpecificationDefinition>(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(SpecificationDefinition), request.Id);
        var group = await catalogStore.FindAsync<SpecificationGroup>(
            request.GroupId,
            ct)
            ?? throw new NotFoundException(nameof(SpecificationGroup), request.GroupId);

        specification.Describe(
            request.Name,
            request.Description,
            request.SortOrder);
        specification.Arrange(group.Id, request.Unit);
        specification.Translate(request.Translations);
        await catalogStore.SaveAsync(ct);
    }
}
