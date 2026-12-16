using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListTags;

namespace NovaCore.Product.API.Endpoints.Tags.Admin;

public sealed class ListTagsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/catalog/tags",
                async (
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
            .Produces<ApiResponse<IReadOnlyList<TagDto>>>();
    }
}
