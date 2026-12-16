using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.DeleteCatalogEntry;

namespace NovaCore.Product.API.Endpoints.Catalog.Admin;

public sealed class DeleteCatalogEntryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/catalog/{kind}/{id:guid}",
                async (
                    [FromRoute] string kind,
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new DeleteCatalogEntryCommand(
                        CatalogKindRoute.Read(kind),
                        id);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Catalog (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_DeleteCatalogEntry")
            .WithDisplayName("Delete Catalog Entry API")
            .Produces<ApiResponse<bool>>();
    }
}
