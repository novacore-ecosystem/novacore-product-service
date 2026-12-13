using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.AddOptionValue;
using NovaCore.Product.Application.Features.Catalog.Commands.CreateOption;

namespace NovaCore.Product.API.Endpoints.Options;

public sealed class AddOptionValueEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/catalog/options/{id:guid}/values", async (
            [FromRoute] Guid id,
            [FromBody] OptionValueInput request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new AddOptionValueCommand(id, request);
            var valueId = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(valueId);
        })
        .WithTags("Options")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_AddOptionValue")
        .WithDisplayName("Add Option Value API")
        .Produces<ApiResponse<Guid>>();
    }
}
