using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.SetProductCategories;

public sealed class SetProductCategoriesHandler(
    IProductReadService productReadService,
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher) : ICommandHandler<SetProductCategoriesCommand>
{
    public async Task Handle(
        SetProductCategoriesCommand request,
        CancellationToken ct = default)
    {
        var product = await productReadService.FindAsync(request.ProductId, ct)
            ?? throw new NotFoundException(nameof(ProductItem), request.ProductId);
        await references.EnsureEntriesAsync<Category>(request.CategoryIds, ct);

        var before = product.Categories
            .Select(x => x.CategoryId)
            .ToList();
        await productWriteService.SetCategoriesAsync(
            product.Id,
            request.CategoryIds,
            ct);
        await publisher.CategoriesChangedAsync(
            product.Id,
            before,
            request.CategoryIds,
            ct);
    }
}
