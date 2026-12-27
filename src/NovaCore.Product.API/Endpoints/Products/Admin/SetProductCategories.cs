using NovaCore.Product.Application.Features.Products.Commands.SetProductCategories;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductCategoriesRequest(
    IReadOnlyList<Guid>? CategoryIds);

public sealed class SetProductCategoriesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Product Categories API",
        "",
        "## User story",
        "As a catalog manager, I replace the categories of a product.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:update`.",
        "- Route values: `id`.",
        "- Send the full list of category ids; categories not listed are removed.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/products/{id:guid}/categories", async (
            [FromRoute] Guid id,
            [FromBody] SetProductCategoriesRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetProductCategoriesCommand(
                id,
                request.CategoryIds ?? []);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Update)
        .WithSummary("Product_SetProductCategories")
        .WithDisplayName("Set Product Categories API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
