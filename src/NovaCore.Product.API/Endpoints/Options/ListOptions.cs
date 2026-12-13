using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListOptions;

namespace NovaCore.Product.API.Endpoints.Options;

public sealed class ListOptionsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/catalog/options", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListOptionsQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<OptionDto>>.Ok(result);
        })
        .WithTags("Options")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListOptions")
        .WithDisplayName("List Options API")
        .Produces<ApiResponse<IReadOnlyList<OptionDto>>>();
    }
}
