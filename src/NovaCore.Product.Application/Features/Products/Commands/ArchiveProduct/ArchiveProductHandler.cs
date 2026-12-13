using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.ArchiveProduct;

public sealed class ArchiveProductHandler(
    IProductWriteService productWriteService,
    ProductChangePublisher publisher) : ICommandHandler<ArchiveProductCommand>
{
    public async Task Handle(
        ArchiveProductCommand request,
        CancellationToken ct = default)
    {
        await productWriteService.ArchiveAsync(request.Id, ct);
        await publisher.UpdatedAsync(request.Id, ct);
    }
}
