using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.PublishProduct;

public sealed class PublishProductHandler(
    IProductWriteService productWriteService,
    ProductChangePublisher publisher) : ICommandHandler<PublishProductCommand>
{
    public async Task Handle(
        PublishProductCommand request,
        CancellationToken ct = default)
    {
        await productWriteService.PublishAsync(request.Id, ct);
        await publisher.UpdatedAsync(request.Id, ct);
    }
}
