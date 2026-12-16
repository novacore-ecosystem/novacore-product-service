using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.SetProductOptions;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductOptionsRequest(
    IReadOnlyList<OptionData>? Options);

public sealed class SetProductOptionsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/products/{id:guid}/options",
                async (
                    [FromRoute] Guid id,
                    [FromBody] SetProductOptionsRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetProductOptionsCommand(
                        id,
                        request.Options ?? []);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Products (Admin)")
            .RequirePermissions(ProductPermissions.Product.Manage)
            .WithSummary("Product_SetProductOptions")
            .WithDisplayName("Set Product Options API")
            .Produces<ApiResponse<bool>>();
    }
}
