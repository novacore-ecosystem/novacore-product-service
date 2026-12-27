using NovaCore.Product.Application.Features.Catalog.Commands.UpdateOptionValue;

namespace NovaCore.Product.API.Endpoints.Options.Admin;

public sealed record UpdateOptionValueRequest(
    string Name,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateOptionValueEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Option Value API",
        "",
        "## User story",
        "As a catalog manager, I rename or reorder one option value.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:update`.",
        "- Route values: `id`, `valueId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/catalog/options/{id:guid}/values/{valueId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid valueId,
            [FromBody] UpdateOptionValueRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateOptionValueCommand(
                id,
                valueId,
                request.Name,
                request.SortOrder,
                request.Translations);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Options (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Update)
        .WithSummary("Product_UpdateOptionValue")
        .WithDisplayName("Update Option Value API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
