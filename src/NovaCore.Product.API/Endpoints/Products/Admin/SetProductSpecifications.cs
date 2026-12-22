using NovaCore.Product.Application.Features.Products.Commands.SetProductSpecifications;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductSpecificationsRequest(
    IReadOnlyList<SpecificationData>? Specifications);

public sealed class SetProductSpecificationsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Product Specifications API",
        "",
        "## User story",
        "As a catalog manager, I replace the specification values of a product.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:manage`.",
        "- Route values: `id`.",
        "- Send the full list of specification entries.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/products/{id:guid}/specifications", async (
            [FromRoute] Guid id,
            [FromBody] SetProductSpecificationsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetProductSpecificationsCommand(
                id,
                request.Specifications ?? []);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_SetProductSpecifications")
        .WithDisplayName("Set Product Specifications API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
