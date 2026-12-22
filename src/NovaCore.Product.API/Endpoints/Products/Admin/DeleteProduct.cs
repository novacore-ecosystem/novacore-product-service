using NovaCore.Product.Application.Features.Products.Commands.DeleteProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class DeleteProductEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Product API",
        "",
        "## User story",
        "As a catalog manager, I delete a product.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/products/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteProductCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_DeleteProduct")
        .WithDisplayName("Delete Product API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
