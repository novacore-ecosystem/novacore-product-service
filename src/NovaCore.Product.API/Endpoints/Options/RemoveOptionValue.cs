using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.RemoveOptionValue;

namespace NovaCore.Product.API.Endpoints.Options;

public sealed class RemoveOptionValueEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/catalog/options/{id:guid}/values/{valueId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid valueId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveOptionValueCommand(id, valueId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Options")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_RemoveOptionValue")
        .WithDisplayName("Remove Option Value API")
        .Produces<ApiResponse<bool>>();
    }
}
