using NovaCore.Product.Application.Features.Catalog.Commands.CreateTag;

namespace NovaCore.Product.API.Endpoints.Tags.Admin;

public sealed record CreateTagRequest(
    string Name,
    string? Slug,
    string? Description,
    string? Color,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class CreateTagEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Tag API",
        "",
        "## User story",
        "As a catalog manager, I add a tag.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:manage`.",
        "- `slug` is optional and generated from `name`; `color` is a display color. A slug already used returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/catalog/tags", async (
            [FromBody] CreateTagRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateTagCommand(
                request.Name,
                request.Slug,
                request.Description,
                request.Color,
                request.SortOrder,
                request.Translations);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tags (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_CreateTag")
        .WithDisplayName("Create Tag API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
