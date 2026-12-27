using NovaCore.Product.Application.Features.Products.Commands.SetProductOptions;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductOptionsRequest(
    IReadOnlyList<OptionData>? Options);

public sealed class SetProductOptionsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Product Options API",
        "",
        "## User story",
        "As a catalog manager, I choose which options and values a product offers.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:update`.",
        "- Route values: `id`.",
        "- Send the full list of options and values.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/products/{id:guid}/options", async (
            [FromRoute] Guid id,
            [FromBody] SetProductOptionsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetProductOptionsCommand(
                id,
                request.Options ?? []);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Update)
        .WithSummary("Product_SetProductOptions")
        .WithDisplayName("Set Product Options API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
