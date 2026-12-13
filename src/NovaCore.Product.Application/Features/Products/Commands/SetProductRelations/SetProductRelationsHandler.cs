using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.SetProductRelations;

public sealed class SetProductRelationsHandler(
    IProductReadService productReadService,
    IProductWriteService productWriteService,
    ProductChangePublisher publisher) : ICommandHandler<SetProductRelationsCommand>
{
    public async Task Handle(
        SetProductRelationsCommand request,
        CancellationToken ct = default)
    {
        var targetIds = request.Relations
            .Select(x => x.TargetProductId)
            .Distinct()
            .ToList();
        var targets = await productReadService.ListByIdsAsync(targetIds, ct);
        if (targets.Count != targetIds.Count)
            throw new NotFoundException("A related product does not exist.");

        await productWriteService.SetRelationsAsync(
            request.ProductId,
            request.Relations,
            ct);
        await publisher.UpdatedAsync(request.ProductId, ct);
    }
}
