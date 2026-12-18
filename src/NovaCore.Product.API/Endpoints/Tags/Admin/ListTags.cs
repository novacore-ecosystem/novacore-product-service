using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListTags;

namespace NovaCore.Product.API.Endpoints.Tags.Admin;

public sealed class ListTagsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Tags API",
        "",
        "## User story",
        "As a user with the right permission, I can list tags.",
        "",
        "## Notes",
        "- Requires permission `product-catalog:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/catalog/tags", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListTagsQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<TagDto>>.Ok(result);
        })
        .WithTags("Tags (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListTags")
        .WithDisplayName("List Tags API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<TagDto>>>();
    }
}
