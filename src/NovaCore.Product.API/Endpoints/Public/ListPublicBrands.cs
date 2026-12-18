using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListBrands;

namespace NovaCore.Product.API.Endpoints.Public;

public sealed class ListPublicBrandsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Public Brands API",
        "",
        "## User story",
        "As a user with the right permission, I can list public brands.",
        "",
        "## Notes",
        "- Public endpoint.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/public/brands", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListBrandsQuery(ActiveOnly: true);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<BrandDto>>.Ok(result);
        })
        .WithTags("Public")
        .AllowAnonymous()
        .WithSummary("Product_ListPublicBrands")
        .WithDisplayName("List Public Brands API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<BrandDto>>>();
    }
}
