using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.ArchiveProduct;

namespace NovaCore.Product.API.Endpoints.Products;

public sealed class ArchiveProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/products/{id:guid}/archive", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ArchiveProductCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_ArchiveProduct")
        .WithDisplayName("Archive Product API")
        .Produces<ApiResponse<bool>>();
    }
}
