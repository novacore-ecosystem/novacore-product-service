using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListCategories;

namespace NovaCore.Product.API.Endpoints.Categories;

public sealed class ListCategoriesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/catalog/categories", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListCategoriesQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<CategoryDto>>.Ok(result);
        })
        .WithTags("Categories")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListCategories")
        .WithDisplayName("List Categories API")
        .Produces<ApiResponse<IReadOnlyList<CategoryDto>>>();
    }
}
