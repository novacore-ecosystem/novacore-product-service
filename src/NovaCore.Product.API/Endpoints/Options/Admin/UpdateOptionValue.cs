using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.UpdateOptionValue;
using NovaCore.Product.Domain.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Options.Admin;

public sealed record UpdateOptionValueRequest(
    string Name,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateOptionValueEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/catalog/options/{id:guid}/values/{valueId:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] Guid valueId,
                    [FromBody] UpdateOptionValueRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateOptionValueCommand(
                        id,
                        valueId,
                        request.Name,
                        request.SortOrder,
                        request.Translations);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Options (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_UpdateOptionValue")
            .WithDisplayName("Update Option Value API")
            .Produces<ApiResponse<bool>>();
    }
}
