using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Commands.RemoveOptionValue;

public sealed class RemoveOptionValueHandler(
    ICatalogStore catalogStore) : ICommandHandler<RemoveOptionValueCommand>
{
    public async Task Handle(
        RemoveOptionValueCommand request,
        CancellationToken ct = default)
    {
        var option = await catalogStore.FindAsync<OptionDefinition>(
            request.OptionId,
            ct)
            ?? throw new NotFoundException(nameof(OptionDefinition), request.OptionId);
        var isValueUsed = await catalogStore.IsValueUsedAsync(
            request.ValueId,
            ct);
        if (isValueUsed)
            throw new ConflictException("A product offers this value.");

        option.RemoveValue(request.ValueId);
        await catalogStore.SaveAsync(ct);
    }
}
