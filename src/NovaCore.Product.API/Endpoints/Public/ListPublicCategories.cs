using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListCategories;

namespace NovaCore.Product.API.Endpoints.Public;

public sealed class ListPublicCategoriesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/public/categories",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListCategoriesQuery(ActiveOnly: true);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<IReadOnlyList<CategoryDto>>.Ok(result);
                })
            .WithTags("Public")
            .AllowAnonymous()
            .WithSummary("Product_ListPublicCategories")
            .WithDisplayName("List Public Categories API")
            .Produces<ApiResponse<IReadOnlyList<CategoryDto>>>();
    }
}
