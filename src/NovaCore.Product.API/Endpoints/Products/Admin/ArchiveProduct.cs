using NovaCore.Product.Application.Features.Products.Commands.ArchiveProduct;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed class ArchiveProductEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Archive Product API",
        "",
        "## User story",
        "As a user with the right permission, I can archive product.",
        "",
        "## Notes",
        "- Requires permission `product:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/products/{id:guid}/archive", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ArchiveProductCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_ArchiveProduct")
        .WithDisplayName("Archive Product API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
