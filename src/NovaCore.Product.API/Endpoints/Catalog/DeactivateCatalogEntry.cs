using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.SetCatalogActive;
using NovaCore.Product.Application.Features.Catalog.Common;

namespace NovaCore.Product.API.Endpoints.Catalog;

public sealed class DeactivateCatalogEntryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/catalog/{kind}/{id:guid}/deactivate", async (
            [FromRoute] CatalogKind kind,
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetCatalogActiveCommand(
                kind,
                id,
                IsActive: false);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Catalog")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_DeactivateCatalogEntry")
        .WithDisplayName("Deactivate Catalog Entry API")
        .Produces<ApiResponse<bool>>();
    }
}
