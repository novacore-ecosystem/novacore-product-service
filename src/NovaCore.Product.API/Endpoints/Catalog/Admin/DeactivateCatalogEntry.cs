using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.SetCatalogActive;

namespace NovaCore.Product.API.Endpoints.Catalog.Admin;

public sealed class DeactivateCatalogEntryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/catalog/{kind}/{id:guid}/deactivate",
                async (
                    [FromRoute] string kind,
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetCatalogActiveCommand(
                        CatalogKindRoute.Read(kind),
                        id,
                        IsActive: false);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Catalog (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_DeactivateCatalogEntry")
            .WithDisplayName("Deactivate Catalog Entry API")
            .Produces<ApiResponse<bool>>();
    }
}
