using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Commands.CreateOption;

public sealed class CreateOptionHandler(
    ICatalogStore catalogStore) : ICommandHandler<CreateOptionCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateOptionCommand request,
        CancellationToken ct = default)
    {
        var code = Domain.ValueObjects.Code.Create(request.Code);
        var options = await catalogStore.ListAsync<OptionDefinition>(ct);
        if (options.Any(x => x.Code == code))
            throw new ConflictException($"The code '{code.Value}' is already used.");

        var option = OptionDefinition.Create(
            code,
            request.Name,
            request.Description,
            request.SortOrder);
        option.Translate(request.Translations);
        foreach (var value in request.Values ?? [])
        {
            var valueCode = Domain.ValueObjects.Code.Create(value.Code);
            option.AddValue(
                valueCode,
                value.Name,
                value.SortOrder,
                value.Translations);
        }

        await catalogStore.AddAsync(option, ct);

        return option.Id;
    }
}
