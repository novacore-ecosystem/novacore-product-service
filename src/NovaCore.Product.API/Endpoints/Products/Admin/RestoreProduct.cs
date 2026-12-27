using NovaCore.Product.Application.Features.Products.Commands.RestoreProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class RestoreProductEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Restore Product API",
        "",
        "## User story",
        "As a catalog manager, I restore an archived product as a draft.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:archive`.",
        "- Route values: `id`.",
        "- Only an archived product can be restored.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/products/{id:guid}/restore", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RestoreProductCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Archive)
        .WithSummary("Product_RestoreProduct")
        .WithDisplayName("Restore Product API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
