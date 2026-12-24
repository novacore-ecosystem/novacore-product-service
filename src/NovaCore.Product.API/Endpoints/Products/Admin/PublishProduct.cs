using NovaCore.Product.Application.Features.Products.Commands.PublishProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class PublishProductEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Publish Product API",
        "",
        "## User story",
        "As a catalog manager, I publish a product so customers can see it.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:publish`.",
        "- Route values: `id`.",
        "- The product needs at least one active variant, and an archived product cannot be published.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/products/{id:guid}/publish", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
