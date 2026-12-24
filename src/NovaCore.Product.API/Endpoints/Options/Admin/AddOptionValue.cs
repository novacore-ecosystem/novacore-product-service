using NovaCore.Product.Application.Features.Catalog.Commands.AddOptionValue;
using NovaCore.Product.Application.Features.Catalog.Commands.CreateOption;

namespace NovaCore.Product.API.Endpoints.Options.Admin;

public sealed class AddOptionValueEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Add Option Value API",
        "",
        "## User story",
        "As a catalog manager, I add a value to a product option such as a color or size.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/catalog/options/{id:guid}/values", async (
            [FromRoute] Guid id,
            [FromBody] OptionValueInput request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new AddOptionValueCommand(id, request);
            var valueId = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(valueId);
        })
        .WithTags("Options (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_AddOptionValue")
        .WithDisplayName("Add Option Value API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
