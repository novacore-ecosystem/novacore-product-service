using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListWarranties;

namespace NovaCore.Product.API.Endpoints.Warranties.Admin;

public sealed class ListWarrantiesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/catalog/warranties",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListWarrantiesQuery(ActiveOnly: false);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<IReadOnlyList<WarrantyDto>>.Ok(result);
                })
            .WithTags("Warranties (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.View)
            .WithSummary("Product_ListWarranties")
            .WithDisplayName("List Warranties API")
            .Produces<ApiResponse<IReadOnlyList<WarrantyDto>>>();
    }
}
