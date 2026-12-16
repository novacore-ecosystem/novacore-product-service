using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateOptionValue;

public sealed class UpdateOptionValueHandler(
    ICatalogStore catalogStore) : ICommandHandler<UpdateOptionValueCommand>
{
    public async Task Handle(
        UpdateOptionValueCommand request,
        CancellationToken ct = default)
    {
        var option = await catalogStore.FindAsync<OptionDefinition>(
            request.OptionId,
            ct)
            ?? throw new NotFoundException(nameof(OptionDefinition), request.OptionId);

        option.ChangeValue(
            request.ValueId,
            request.Name,
            request.SortOrder,
            request.Translations);
        await catalogStore.SaveAsync(ct);
    }
}
