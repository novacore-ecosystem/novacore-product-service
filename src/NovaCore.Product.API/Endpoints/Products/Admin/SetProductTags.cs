using NovaCore.Product.Application.Features.Products.Commands.SetProductTags;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductTagsRequest(IReadOnlyList<Guid>? TagIds);

public sealed class SetProductTagsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Product Tags API",
        "",
        "## User story",
        "As a catalog manager, I replace the tags of a product.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:update`.",
        "- Route values: `id`.",
        "- Send the full list of tag ids.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/products/{id:guid}/tags", async (
            [FromRoute] Guid id,
            [FromBody] SetProductTagsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetProductTagsCommand(
                id,
                request.TagIds ?? []);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Update)
        .WithSummary("Product_SetProductTags")
        .WithDisplayName("Set Product Tags API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
