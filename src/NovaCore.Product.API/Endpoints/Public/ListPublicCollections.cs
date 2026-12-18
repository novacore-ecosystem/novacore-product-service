using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListCollections;

namespace NovaCore.Product.API.Endpoints.Public;

public sealed class ListPublicCollectionsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Public Collections API",
        "",
        "## User story",
        "As a user with the right permission, I can list public collections.",
        "",
        "## Notes",
        "- Public endpoint.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/public/collections", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListCollectionsQuery(ActiveOnly: true);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<CollectionDto>>.Ok(result);
        })
        .WithTags("Public")
        .AllowAnonymous()
        .WithSummary("Product_ListPublicCollections")
        .WithDisplayName("List Public Collections API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<CollectionDto>>>();
    }
}
