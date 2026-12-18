using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListSpecificationGroups;

namespace NovaCore.Product.API.Endpoints.Specifications.Admin;

public sealed class ListSpecificationGroupsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Specification Groups API",
        "",
        "## User story",
        "As a user with the right permission, I can list specification groups.",
        "",
        "## Notes",
        "- Requires permission `product-catalog:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/catalog/specificationgroups", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListSpecificationGroupsQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<SpecificationGroupDto>>.Ok(result);
        })
        .WithTags("Specifications (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListSpecificationGroups")
        .WithDisplayName("List Specification Groups API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<SpecificationGroupDto>>>();
    }
}
