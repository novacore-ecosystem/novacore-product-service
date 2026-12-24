using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListOptions;

namespace NovaCore.Product.API.Endpoints.Options.Admin;

public sealed class ListOptionsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Options API",
        "",
        "## User story",
        "As a catalog manager, I list the options with their values.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/catalog/options", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListOptionsQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<OptionDto>>.Ok(result);
        })
        .WithTags("Options (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListOptions")
        .WithDisplayName("List Options API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<OptionDto>>>();
    }
}
