using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateSpecification;

public sealed class CreateSpecificationHandler(
    ICatalogStore catalogStore) : ICommandHandler<CreateSpecificationCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateSpecificationCommand request,
        CancellationToken ct = default)
    {
        var group = await catalogStore.FindAsync<SpecificationGroup>(
            request.GroupId,
            ct)
            ?? throw new NotFoundException(nameof(SpecificationGroup), request.GroupId);

        var code = Domain.ValueObjects.Code.Create(request.Code);
        var specifications = await catalogStore.ListAsync<SpecificationDefinition>(ct);
        if (specifications.Any(x => x.Code == code))
            throw new ConflictException($"The code '{code.Value}' is already used.");

        var specification = SpecificationDefinition.Create(
            group.Id,
            code,
            request.DataType,
            request.Name,
            request.Description,
            request.SortOrder);
        specification.Arrange(group.Id, request.Unit);
        specification.Translate(request.Translations);
        await catalogStore.AddAsync(specification, ct);

        return specification.Id;
    }
}
