using NovaCore.Product.Application.Features.Products.Commands.SetProductMedia;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductMediaRequest(IReadOnlyList<MediaData>? Media);

public sealed class SetProductMediaEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Product Media API",
        "",
        "## User story",
        "As a catalog manager, I replace the images, videos and documents of a product.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:update`.",
        "- Route values: `id`.",
        "- Send the full media list in display order.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/products/{id:guid}/media", async (
            [FromRoute] Guid id,
            [FromBody] SetProductMediaRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetProductMediaCommand(
                id,
                request.Media ?? []);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Update)
        .WithSummary("Product_SetProductMedia")
        .WithDisplayName("Set Product Media API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
