using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Features.Products.Common;
using NovaCore.Product.Application.Features.Products.DTOs;

namespace NovaCore.Product.Application.Features.Products.Queries.GetPublishedProduct;

public sealed class GetPublishedProductHandler(
    IProductReadService productReadService,
    PublishedProductBuilder builder) : IQueryHandler<GetPublishedProductQuery, PublishedProductDto>
{
    public async Task<PublishedProductDto> Handle(
        GetPublishedProductQuery request,
        CancellationToken ct = default)
    {
        var slug = Domain.ValueObjects.Slug.Create(request.Slug);
        var product = await productReadService.FindBySlugAsync(slug, ct);
        if (product?.Status != ProductStatus.Published)
            throw new NotFoundException(nameof(ProductItem), request.Slug);

        return await builder.BuildAsync(
            product,
            request.Language,
            ct);
    }
}
