using NovaCore.Product.Application.Features.Catalog.Commands.CreateCategory;

namespace NovaCore.Product.API.Endpoints.Categories.Admin;

public sealed record CreateCategoryRequest(
    string Name,
    string? Slug,
    string? Description,
    Guid? ParentId,
    string? ImageUrl,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class CreateCategoryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Category API",
        "",
        "## User story",
        "As a catalog manager, I add a category, optionally under a parent.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:manage`.",
        "- `slug` is optional and generated from `name` when empty. `translations` is keyed by language code.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/catalog/categories", async (
            [FromBody] CreateCategoryRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateCategoryCommand(
                request.Name,
                request.Slug,
                request.Description,
                request.ParentId,
                request.ImageUrl,
                request.SortOrder,
                request.Translations);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Categories (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_CreateCategory")
        .WithDisplayName("Create Category API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
