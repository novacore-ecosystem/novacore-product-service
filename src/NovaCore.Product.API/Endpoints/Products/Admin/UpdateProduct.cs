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
        "As a user with the right permission, I can update product.",
        "",
        "## Notes",
        "- Requires permission `product:manage`.",
        "- Route values: `id`.",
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
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_UpdateProduct")
        .WithDisplayName("Update Product API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
