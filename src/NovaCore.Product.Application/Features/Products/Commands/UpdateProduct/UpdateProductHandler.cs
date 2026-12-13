using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Common;

namespace NovaCore.Product.Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductHandler(
    IProductReadService productReadService,
    IProductWriteService productWriteService,
    ProductReferences references,
    ProductChangePublisher publisher) : ICommandHandler<UpdateProductCommand>
{
    public async Task Handle(
        UpdateProductCommand request,
        CancellationToken ct = default)
    {
        var product = await productReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ProductItem), request.Id);

        var slug = string.IsNullOrWhiteSpace(request.Slug)
            ? product.Slug
            : Domain.ValueObjects.Slug.Create(request.Slug);
        var taken = await productReadService.IsSlugTakenAsync(
            slug,
            product.Id,
            ct);
        if (taken)
            throw new ConflictException($"The slug '{slug.Value}' is already used.");

        await references.EnsureBrandAsync(request.Product.BrandId, ct);
        await productWriteService.UpdateDetailsAsync(
            product.Id,
            slug,
            request.Product,
            request.IsFeatured,
            ct);
        await publisher.UpdatedWithVariantsAsync(product.Id, ct);
    }
}
