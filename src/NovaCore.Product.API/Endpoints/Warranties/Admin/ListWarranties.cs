using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListWarranties;

namespace NovaCore.Product.API.Endpoints.Warranties.Admin;

public sealed class ListWarrantiesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Warranties API",
        "",
        "## User story",
        "As a catalog manager, I list the warranty policies.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/catalog/warranties", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListWarrantiesQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<WarrantyDto>>.Ok(result);
        })
        .WithTags("Warranties (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListWarranties")
        .WithDisplayName("List Warranties API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<WarrantyDto>>>();
    }
}
