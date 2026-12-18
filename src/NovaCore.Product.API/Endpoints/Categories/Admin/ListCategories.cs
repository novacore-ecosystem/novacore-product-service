using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListCategories;

namespace NovaCore.Product.API.Endpoints.Categories.Admin;

public sealed class ListCategoriesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Categories API",
        "",
        "## User story",
        "As a user with the right permission, I can list categories.",
        "",
        "## Notes",
        "- Requires permission `product-catalog:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/catalog/categories", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListCategoriesQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<CategoryDto>>.Ok(result);
        })
        .WithTags("Categories (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListCategories")
        .WithDisplayName("List Categories API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<CategoryDto>>>();
    }
}
