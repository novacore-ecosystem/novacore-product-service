using NovaCore.Product.Application.Features.Products.DTOs;
using NovaCore.Product.Application.Features.Products.Queries.GetPublishedProduct;

namespace NovaCore.Product.API.Endpoints.Public;

public sealed class GetPublicProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/public/products/{slug}",
                async (
                    [FromRoute] string slug,
                    [FromQuery] string? language,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetPublishedProductQuery(slug, language);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<PublishedProductDto>.Ok(result);
                })
            .WithTags("Public")
            .AllowAnonymous()
            .WithSummary("Product_GetPublicProduct")
            .WithDisplayName("Get Public Product API")
            .Produces<ApiResponse<PublishedProductDto>>();
    }
}
