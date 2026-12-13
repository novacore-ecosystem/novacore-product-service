using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.SetProductOptions;

public sealed class SetProductOptionsHandler(
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher) : ICommandHandler<SetProductOptionsCommand>
{
    public async Task Handle(
        SetProductOptionsCommand request,
        CancellationToken ct = default)
    {
        await references.EnsureOptionsAsync(request.Options, ct);

        await productWriteService.SetOptionsAsync(
            request.ProductId,
            request.Options,
            ct);
        await publisher.UpdatedAsync(request.ProductId, ct);
    }
}
