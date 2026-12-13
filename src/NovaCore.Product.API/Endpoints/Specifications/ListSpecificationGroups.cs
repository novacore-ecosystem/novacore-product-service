using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.DTOs;
using NovaCore.Product.Application.Features.Catalog.Queries.ListSpecificationGroups;

namespace NovaCore.Product.API.Endpoints.Specifications;

public sealed class ListSpecificationGroupsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/catalog/specificationgroups", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListSpecificationGroupsQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<SpecificationGroupDto>>.Ok(result);
        })
        .WithTags("Specifications")
        .RequirePermissions(ProductPermissions.Catalog.View)
        .WithSummary("Product_ListSpecificationGroups")
        .WithDisplayName("List Specification Groups API")
        .Produces<ApiResponse<IReadOnlyList<SpecificationGroupDto>>>();
    }
}
