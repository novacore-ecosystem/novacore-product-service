using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.SetProductSpecifications;

public sealed class SetProductSpecificationsHandler(
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher) : ICommandHandler<SetProductSpecificationsCommand>
{
    public async Task Handle(
        SetProductSpecificationsCommand request,
        CancellationToken ct = default)
    {
        await references.EnsureSpecificationsAsync(request.Specifications, ct);

        await productWriteService.SetSpecificationsAsync(
            request.ProductId,
            request.Specifications,
            ct);
        await publisher.UpdatedAsync(request.ProductId, ct);
    }
}
