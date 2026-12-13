using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.ReorderVariants;

public sealed class ReorderVariantsHandler(
    IProductWriteService productWriteService,
    ProductChangePublisher publisher) : ICommandHandler<ReorderVariantsCommand>
{
    public async Task Handle(
        ReorderVariantsCommand request,
        CancellationToken ct = default)
    {
        await productWriteService.ReorderVariantsAsync(
            request.ProductId,
            request.VariantIds,
            ct);
        await publisher.UpdatedAsync(request.ProductId, ct);
    }
}
