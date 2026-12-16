using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.UpdateSpecificationGroup;
using NovaCore.Product.Domain.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Specifications.Admin;

public sealed record UpdateSpecificationGroupRequest(
    string Name,
    string? Description,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateSpecificationGroupEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/catalog/specificationgroups/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromBody] UpdateSpecificationGroupRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateSpecificationGroupCommand(
                        id,
                        request.Name,
                        request.Description,
                        request.SortOrder,
                        request.Translations);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Specifications (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_UpdateSpecificationGroup")
            .WithDisplayName("Update Specification Group API")
            .Produces<ApiResponse<bool>>();
    }
}
