using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.UpdateTag;
using NovaCore.Product.Domain.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Tags.Admin;

public sealed record UpdateTagRequest(
    string Name,
    string? Slug,
    string? Description,
    string? Color,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateTagEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/catalog/tags/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromBody] UpdateTagRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateTagCommand(
                        id,
                        request.Name,
                        request.Slug,
                        request.Description,
                        request.Color,
                        request.SortOrder,
                        request.Translations);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Tags (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_UpdateTag")
            .WithDisplayName("Update Tag API")
            .Produces<ApiResponse<bool>>();
    }
}
