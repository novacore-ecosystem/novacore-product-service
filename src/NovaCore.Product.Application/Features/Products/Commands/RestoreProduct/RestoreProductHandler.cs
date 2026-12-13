using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.RestoreProduct;

public sealed class RestoreProductHandler(
    IProductWriteService productWriteService,
    ProductChangePublisher publisher) : ICommandHandler<RestoreProductCommand>
{
    public async Task Handle(
        RestoreProductCommand request,
        CancellationToken ct = default)
    {
        await productWriteService.RestoreAsync(request.Id, ct);
        await publisher.UpdatedAsync(request.Id, ct);
    }
}
