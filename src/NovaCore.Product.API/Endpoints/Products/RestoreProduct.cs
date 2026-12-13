using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.RestoreProduct;

namespace NovaCore.Product.API.Endpoints.Products;

public sealed class RestoreProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/products/{id:guid}/restore", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RestoreProductCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_RestoreProduct")
        .WithDisplayName("Restore Product API")
        .Produces<ApiResponse<bool>>();
    }
}
