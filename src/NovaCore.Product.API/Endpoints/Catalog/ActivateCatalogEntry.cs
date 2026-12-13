using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.SetCatalogActive;

namespace NovaCore.Product.API.Endpoints.Catalog;

public sealed class ActivateCatalogEntryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/catalog/{kind}/{id:guid}/activate", async (
            [FromRoute] string kind,
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetCatalogActiveCommand(
                CatalogKindRoute.Read(kind),
                id,
                IsActive: true);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Catalog")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_ActivateCatalogEntry")
        .WithDisplayName("Activate Catalog Entry API")
        .Produces<ApiResponse<bool>>();
    }
}
