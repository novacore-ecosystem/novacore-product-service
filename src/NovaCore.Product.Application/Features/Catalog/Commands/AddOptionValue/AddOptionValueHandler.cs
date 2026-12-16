using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Commands.AddOptionValue;

public sealed class AddOptionValueHandler(
    ICatalogStore catalogStore) : ICommandHandler<AddOptionValueCommand, Guid>
{
    public async Task<Guid> Handle(
        AddOptionValueCommand request,
        CancellationToken ct = default)
    {
        var option = await catalogStore.FindAsync<OptionDefinition>(
            request.OptionId,
            ct)
            ?? throw new NotFoundException(nameof(OptionDefinition), request.OptionId);

        var code = Domain.ValueObjects.Code.Create(request.Value.Code);
        var value = option.AddValue(
            code,
            request.Value.Name,
            request.Value.SortOrder,
            request.Value.Translations);
        await catalogStore.SaveAsync(ct);

        return value.Id;
    }
}
