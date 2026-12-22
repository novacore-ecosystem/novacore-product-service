using NovaCore.Product.Application.Features.Products.Commands.SubmitProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class SubmitProductEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Submit Product API",
        "",
        "## User story",
        "As a catalog manager, I send a draft product for approval.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:manage`.",
        "- Route values: `id`.",
        "- Only a draft can be submitted.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/products/{id:guid}/submit", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SubmitProductCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_SubmitProduct")
        .WithDisplayName("Submit Product API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
