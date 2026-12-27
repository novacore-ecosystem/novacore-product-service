using NovaCore.Product.Application.Features.Products.Commands.RebuildSearchIndex;

namespace NovaCore.Product.API.Endpoints.Search.Admin;

public sealed class RebuildSearchIndexEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Rebuild Search Index API",
        "",
        "## User story",
        "As a platform operator, I rebuild the product search index from the database.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:reindex`.",
        "- Use it after bulk changes or when search results look stale. The response is the number of products indexed.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/search/rebuild", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RebuildSearchIndexCommand();
            var written = await sender.Send(command, ct);
            return ApiResponse<int>.Ok(written);
        })
        .WithTags("Search (Admin)")
        .RequirePermissions(ProductPermissions.Product.Reindex)
        .WithSummary("Product_RebuildSearchIndex")
        .WithDisplayName("Rebuild Search Index API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<int>>();
    }
}
