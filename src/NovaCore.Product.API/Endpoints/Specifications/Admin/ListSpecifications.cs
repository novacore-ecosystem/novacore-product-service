using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListSpecifications;

namespace NovaCore.Product.API.Endpoints.Specifications.Admin;

public sealed class ListSpecificationsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/catalog/specifications",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListSpecificationsQuery(ActiveOnly: false);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<IReadOnlyList<SpecificationDto>>.Ok(result);
                })
            .WithTags("Specifications (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.View)
            .WithSummary("Product_ListSpecifications")
            .WithDisplayName("List Specifications API")
            .Produces<ApiResponse<IReadOnlyList<SpecificationDto>>>();
    }
}
