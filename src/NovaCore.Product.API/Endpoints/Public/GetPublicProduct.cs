using NovaCore.Product.Application.Features.Products.DTOs;
using NovaCore.Product.Application.Features.Products.Queries.GetPublishedProduct;

namespace NovaCore.Product.API.Endpoints.Public;

public sealed class GetPublicProductEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Public Product API",
        "",
        "## User story",
        "As a user with the right permission, I can get public product.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- Route values: `slug`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/public/products/{slug}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PublishedProductDto>>();
    }
}
