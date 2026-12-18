using NovaCore.Product.Application.Features.Products.Commands.HideProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class HideProductEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Hide Product API",
        "",
        "## User story",
        "As a user with the right permission, I can hide product.",
        "",
        "## Notes",
        "- Requires permission `product:publish`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/products/{id:guid}/hide", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new HideProductCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Publish)
        .WithSummary("Product_HideProduct")
        .WithDisplayName("Hide Product API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
