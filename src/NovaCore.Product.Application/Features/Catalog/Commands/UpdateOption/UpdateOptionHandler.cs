using NovaCore.Product.Application.Abstractions.Persistence;

namespace NovaCore.Product.Application.Features.Catalog.Commands.UpdateOption;

public sealed class UpdateOptionHandler(
    ICatalogStore catalogStore) : ICommandHandler<UpdateOptionCommand>
{
    public async Task Handle(
        UpdateOptionCommand request,
        CancellationToken ct = default)
    {
        var option = await catalogStore.FindAsync<OptionDefinition>(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(OptionDefinition), request.Id);

        option.Describe(
            request.Name,
            request.Description,
            request.SortOrder);
        option.Translate(request.Translations);
        await catalogStore.SaveAsync(ct);
    }
}
