using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListCollections;

namespace NovaCore.Product.API.Endpoints.Collections;

public sealed class ListCollectionsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/catalog/collections", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListCollectionsQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<CollectionDto>>.Ok(result);
        })
        .WithTags("Collections")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListCollections")
        .WithDisplayName("List Collections API")
        .Produces<ApiResponse<IReadOnlyList<CollectionDto>>>();
    }
}
