using NovaCore.Product.Application.Features.Products.Commands.PublishProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class PublishProductEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Publish Product API",
        "",
        "## User story",
        "As a user with the right permission, I can publish product.",
        "",
        "## Notes",
        "- Requires permission `product:publish`.",
        "- Route values: `id`.",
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
