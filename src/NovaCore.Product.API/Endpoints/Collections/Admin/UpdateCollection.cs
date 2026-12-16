using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.UpdateCollection;
using NovaCore.Product.Domain.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Collections.Admin;

public sealed record UpdateCollectionRequest(
    string Name,
    string? Slug,
    string? Description,
    string? BannerUrl,
    DateTime? StartAt,
    DateTime? EndAt,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateCollectionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/catalog/collections/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromBody] UpdateCollectionRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateCollectionCommand(
                        id,
                        request.Name,
                        request.Slug,
                        request.Description,
                        request.BannerUrl,
                        request.StartAt,
                        request.EndAt,
                        request.SortOrder,
                        request.Translations);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Collections (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_UpdateCollection")
            .WithDisplayName("Update Collection API")
            .Produces<ApiResponse<bool>>();
    }
}
