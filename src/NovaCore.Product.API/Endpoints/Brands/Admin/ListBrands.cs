using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListBrands;

namespace NovaCore.Product.API.Endpoints.Brands.Admin;

public sealed class ListBrandsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/catalog/brands",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListBrandsQuery(ActiveOnly: false);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<IReadOnlyList<BrandDto>>.Ok(result);
                })
            .WithTags("Brands (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.View)
            .WithSummary("Product_ListBrands")
            .WithDisplayName("List Brands API")
            .Produces<ApiResponse<IReadOnlyList<BrandDto>>>();
    }
}
