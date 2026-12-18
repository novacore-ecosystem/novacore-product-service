using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListTags;

namespace NovaCore.Product.API.Endpoints.Public;

public sealed class ListPublicTagsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Public Tags API",
        "",
        "## User story",
        "As a user with the right permission, I can list public tags.",
        "",
        "## Notes",
        "- Public endpoint.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/public/tags", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListTagsQuery(ActiveOnly: true);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<TagDto>>.Ok(result);
        })
        .WithTags("Public")
        .AllowAnonymous()
        .WithSummary("Product_ListPublicTags")
        .WithDisplayName("List Public Tags API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<TagDto>>>();
    }
}
