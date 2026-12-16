using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.PublishProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class PublishProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/products/{id:guid}/publish",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new PublishProductCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Products (Admin)")
            .RequirePermissions(ProductPermissions.Product.Publish)
            .WithSummary("Product_PublishProduct")
            .WithDisplayName("Publish Product API")
            .Produces<ApiResponse<bool>>();
    }
}
