using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.SetProductMedia;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductMediaRequest(IReadOnlyList<MediaData>? Media);

public sealed class SetProductMediaEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/products/{id:guid}/media",
                async (
                    [FromRoute] Guid id,
                    [FromBody] SetProductMediaRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetProductMediaCommand(
                        id,
                        request.Media ?? []);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Products (Admin)")
            .RequirePermissions(ProductPermissions.Product.Manage)
            .WithSummary("Product_SetProductMedia")
            .WithDisplayName("Set Product Media API")
            .Produces<ApiResponse<bool>>();
    }
}
