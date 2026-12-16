using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListTags;

namespace NovaCore.Product.API.Endpoints.Public;

public sealed class ListPublicTagsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/public/tags",
                async (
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
            .Produces<ApiResponse<IReadOnlyList<TagDto>>>();
    }
}
