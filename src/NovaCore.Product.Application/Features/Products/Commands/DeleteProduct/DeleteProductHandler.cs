using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.DeleteProduct;

public sealed class DeleteProductHandler(
    IProductReadService productReadService,
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher) : ICommandHandler<DeleteProductCommand>
{
    public async Task Handle(
        DeleteProductCommand request,
        CancellationToken ct = default)
    {
        var product = await productReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ProductItem), request.Id);
        var variantIds = product.Variants
            .Select(x => x.Id)
            .ToList();
        await references.EnsureNotInBundleAsync(variantIds, ct);

        await productWriteService.DeleteAsync(product.Id, ct);
        await publisher.DeletedAsync(product.Id, ct);
    }
}
