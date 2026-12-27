using NovaCore.Product.Application.Features.Products.Commands.AddVariant;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Variants.Admin;

public sealed class AddVariantEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Add Variant API",
        "",
        "## User story",
        "As a catalog manager, I add a sellable variant to a product.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:update`.",
        "- Route values: `id`.",
        "- `variant` and its `pricing` are required.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/products/{id:guid}/variants", async (
            [FromRoute] Guid id,
            [FromBody] VariantData request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new AddVariantCommand(id, request);
            var variantId = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(variantId);
        })
        .WithTags("Variants (Admin)")
        .RequirePermissions(ProductPermissions.Product.Update)
        .WithSummary("Product_AddVariant")
        .WithDisplayName("Add Variant API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
