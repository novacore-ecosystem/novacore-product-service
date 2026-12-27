using NovaCore.Product.Application.Features.Catalog.Commands.UpdateOption;

namespace NovaCore.Product.API.Endpoints.Options.Admin;

public sealed record UpdateOptionRequest(
    string Name,
    string? Description,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateOptionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Option API",
        "",
        "## User story",
        "As a catalog manager, I rename or reorder an option.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:update`.",
        "- Route values: `id`.",
        "- The option code cannot change.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/catalog/options/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateOptionRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateOptionCommand(
                id,
                request.Name,
                request.Description,
                request.SortOrder,
                request.Translations);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Options (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Update)
        .WithSummary("Product_UpdateOption")
        .WithDisplayName("Update Option API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
