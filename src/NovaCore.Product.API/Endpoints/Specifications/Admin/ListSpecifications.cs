using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListSpecifications;

namespace NovaCore.Product.API.Endpoints.Specifications.Admin;

public sealed class ListSpecificationsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Specifications API",
        "",
        "## User story",
        "As a catalog manager, I list the specifications.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/catalog/specifications", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListSpecificationsQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<SpecificationDto>>.Ok(result);
        })
        .WithTags("Specifications (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListSpecifications")
        .WithDisplayName("List Specifications API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<SpecificationDto>>>();
    }
}
