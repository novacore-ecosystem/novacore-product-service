using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateSpecificationGroup;

public sealed class CreateSpecificationGroupHandler(
    ICatalogStore catalogStore) : ICommandHandler<CreateSpecificationGroupCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateSpecificationGroupCommand request,
        CancellationToken ct = default)
    {
        var code = Domain.ValueObjects.Code.Create(request.Code);
        var groups = await catalogStore.ListAsync<SpecificationGroup>(ct);
        if (groups.Any(x => x.Code == code))
            throw new ConflictException($"The code '{code.Value}' is already used.");

        var group = SpecificationGroup.Create(
            code,
            request.Name,
            request.Description,
            request.SortOrder);
        group.Translate(request.Translations);
        await catalogStore.AddAsync(group, ct);

        return group.Id;
    }
}
