using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListCollections;

namespace NovaCore.Product.API.Endpoints.Collections.Admin;

public sealed class ListCollectionsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Collections API",
        "",
        "## User story",
        "As a user with the right permission, I can list collections.",
        "",
        "## Notes",
        "- Requires permission `product-catalog:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/catalog/collections", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListCollectionsQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<CollectionDto>>.Ok(result);
        })
        .WithTags("Collections (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListCollections")
        .WithDisplayName("List Collections API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<CollectionDto>>>();
    }
}
