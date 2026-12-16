using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.SetProductRelations;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductRelationsRequest(
    IReadOnlyList<RelationData>? Relations);

public sealed class SetProductRelationsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/products/{id:guid}/relations",
                async (
                    [FromRoute] Guid id,
                    [FromBody] SetProductRelationsRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetProductRelationsCommand(
                        id,
                        request.Relations ?? []);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Products (Admin)")
            .RequirePermissions(ProductPermissions.Product.Manage)
            .WithSummary("Product_SetProductRelations")
            .WithDisplayName("Set Product Relations API")
            .Produces<ApiResponse<bool>>();
    }
}
