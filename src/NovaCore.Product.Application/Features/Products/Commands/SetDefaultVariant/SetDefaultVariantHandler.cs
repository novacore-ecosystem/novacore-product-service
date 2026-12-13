using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.SetDefaultVariant;

public sealed class SetDefaultVariantHandler(
    IProductWriteService productWriteService,
    ProductChangePublisher publisher) : ICommandHandler<SetDefaultVariantCommand>
{
    public async Task Handle(
        SetDefaultVariantCommand request,
        CancellationToken ct = default)
    {
        await productWriteService.SetDefaultVariantAsync(
            request.ProductId,
            request.VariantId,
            ct);
        await publisher.UpdatedAsync(request.ProductId, ct);
    }
}
