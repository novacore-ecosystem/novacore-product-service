using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.SetProductTags;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductTagsRequest(IReadOnlyList<Guid>? TagIds);

public sealed class SetProductTagsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/products/{id:guid}/tags",
                async (
                    [FromRoute] Guid id,
                    [FromBody] SetProductTagsRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetProductTagsCommand(
                        id,
                        request.TagIds ?? []);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Products (Admin)")
            .RequirePermissions(ProductPermissions.Product.Manage)
            .WithSummary("Product_SetProductTags")
            .WithDisplayName("Set Product Tags API")
            .Produces<ApiResponse<bool>>();
    }
}
