using NovaCore.Product.Application.Abstractions.Persistence;
using NovaCore.Product.Application.Abstractions.Stock;
using NovaCore.Product.Application.Features.Products.DTOs;

namespace NovaCore.Product.Application.Features.Products.Queries.GetProduct;

public sealed class GetProductHandler(
    IProductReadService productReadService,
    IStockReader stockReader) : IQueryHandler<GetProductQuery, ProductDto>
{
    public async Task<ProductDto> Handle(
        GetProductQuery request,
        CancellationToken ct = default)
    {
        var product = await productReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ProductItem), request.Id);

        var counted = product.Variants
            .Where(x => x.TracksStock || x.IsBundle)
            .Select(x => x.Id)
            .ToList();
        var levels = await stockReader.ReadAsync(counted, ct);

        return ProductDto.From(product, levels);
    }
}
