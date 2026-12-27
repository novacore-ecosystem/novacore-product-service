using NovaCore.Product.Application.Features.Products.Commands.UpdateProduct;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record UpdateProductRequest(
    ProductData Product,
    string? Slug,
    bool IsFeatured);

public sealed class UpdateProductEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Product API",
        "",
        "## User story",
        "As a catalog manager, I change a product's data, slug and featured flag.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:update`.",
        "- Route values: `id`.",
        "- A slug used by another product returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/products/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateProductRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateProductCommand(
                id,
                request.Product,
                request.Slug,
                request.IsFeatured);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Update)
        .WithSummary("Product_UpdateProduct")
        .WithDisplayName("Update Product API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
