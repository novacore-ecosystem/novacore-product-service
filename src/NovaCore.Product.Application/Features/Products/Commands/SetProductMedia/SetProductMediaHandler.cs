using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.SetProductMedia;

public sealed class SetProductMediaHandler(
    IProductWriteService productWriteService,
    ProductChangePublisher publisher) : ICommandHandler<SetProductMediaCommand>
{
    public async Task Handle(
        SetProductMediaCommand request,
        CancellationToken ct = default)
    {
        await productWriteService.SetMediaAsync(
            request.ProductId,
            request.Media,
            ct);
        await publisher.UpdatedAsync(request.ProductId, ct);
    }
}
