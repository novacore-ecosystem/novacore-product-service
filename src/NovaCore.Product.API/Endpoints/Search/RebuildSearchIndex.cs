using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.RebuildSearchIndex;

namespace NovaCore.Product.API.Endpoints.Search;

public sealed class RebuildSearchIndexEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/search/rebuild", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RebuildSearchIndexCommand();
            var written = await sender.Send(command, ct);
            return ApiResponse<int>.Ok(written);
        })
        .WithTags("Search")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_RebuildSearchIndex")
        .WithDisplayName("Rebuild Search Index API")
        .Produces<ApiResponse<int>>();
    }
}
