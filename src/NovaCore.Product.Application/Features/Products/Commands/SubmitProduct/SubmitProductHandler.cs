using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.SubmitProduct;

public sealed class SubmitProductHandler(
    IProductWriteService productWriteService,
    ProductChangePublisher publisher) : ICommandHandler<SubmitProductCommand>
{
    public async Task Handle(
        SubmitProductCommand request,
        CancellationToken ct = default)
    {
        await productWriteService.SubmitAsync(request.Id, ct);
        await publisher.UpdatedAsync(request.Id, ct);
    }
}
