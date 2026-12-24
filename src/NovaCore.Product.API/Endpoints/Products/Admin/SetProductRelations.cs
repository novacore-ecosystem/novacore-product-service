using NovaCore.Product.Application.Features.Products.Commands.SetProductRelations;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductRelationsRequest(
    IReadOnlyList<RelationData>? Relations);

public sealed class SetProductRelationsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Product Relations API",
        "",
        "## User story",
        "As a catalog manager, I link related products such as accessories or alternatives.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:manage`.",
        "- Route values: `id`.",
        "- Send the full list. A related product that does not exist returns 404.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/products/{id:guid}/relations", async (
            [FromRoute] Guid id,
            [FromBody] SetProductRelationsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetProductRelationsCommand(
                id,
                request.Relations ?? []);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_SetProductRelations")
        .WithDisplayName("Set Product Relations API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
