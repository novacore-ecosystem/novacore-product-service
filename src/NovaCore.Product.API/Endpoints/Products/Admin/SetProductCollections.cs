using NovaCore.Product.Application.Features.Products.Commands.SetProductCollections;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductCollectionsRequest(
    IReadOnlyList<Guid>? CollectionIds);

public sealed class SetProductCollectionsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Product Collections API",
        "",
        "## User story",
        "As a catalog manager, I replace the collections of a product.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:update`.",
        "- Route values: `id`.",
        "- Send the full list of collection ids.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/products/{id:guid}/collections", async (
            [FromRoute] Guid id,
            [FromBody] SetProductCollectionsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetProductCollectionsCommand(
                id,
                request.CollectionIds ?? []);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Update)
        .WithSummary("Product_SetProductCollections")
        .WithDisplayName("Set Product Collections API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
