using NovaCore.Product.Application.Features.Catalog.Commands.UpdateTag;

namespace NovaCore.Product.API.Endpoints.Tags.Admin;

public sealed record UpdateTagRequest(
    string Name,
    string? Slug,
    string? Description,
    string? Color,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateTagEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Tag API",
        "",
        "## User story",
        "As a catalog manager, I change a tag.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:manage`.",
        "- Route values: `id`.",
        "- A slug used by another tag returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/catalog/tags/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateTagRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateTagCommand(
                id,
                request.Name,
                request.Slug,
                request.Description,
                request.Color,
                request.SortOrder,
                request.Translations);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Tags (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_UpdateTag")
        .WithDisplayName("Update Tag API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
