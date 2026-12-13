using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.HideProduct;

public sealed class HideProductHandler(
    IProductWriteService productWriteService,
    ProductChangePublisher publisher) : ICommandHandler<HideProductCommand>
{
    public async Task Handle(
        HideProductCommand request,
        CancellationToken ct = default)
    {
        await productWriteService.HideAsync(request.Id, ct);
        await publisher.UpdatedAsync(request.Id, ct);
    }
}
