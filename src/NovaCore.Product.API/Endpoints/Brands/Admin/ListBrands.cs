using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListBrands;

namespace NovaCore.Product.API.Endpoints.Brands.Admin;

public sealed class ListBrandsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Brands API",
        "",
        "## User story",
        "As a user with the right permission, I can list brands.",
        "",
        "## Notes",
        "- Requires permission `product-catalog:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/catalog/brands", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListBrandsQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<BrandDto>>.Ok(result);
        })
        .WithTags("Brands (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListBrands")
        .WithDisplayName("List Brands API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<BrandDto>>>();
    }
}
