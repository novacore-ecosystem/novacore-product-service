using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.DeleteCatalogEntry;
using NovaCore.Product.Application.Features.Catalog.Common;

namespace NovaCore.Product.API.Endpoints.Catalog;

public sealed class DeleteCatalogEntryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/catalog/{kind}/{id:guid}", async (
            [FromRoute] CatalogKind kind,
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteCatalogEntryCommand(kind, id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Catalog")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_DeleteCatalogEntry")
        .WithDisplayName("Delete Catalog Entry API")
        .Produces<ApiResponse<bool>>();
    }
}
