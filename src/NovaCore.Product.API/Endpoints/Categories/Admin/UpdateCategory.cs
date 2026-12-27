using NovaCore.Product.Application.Features.Catalog.Commands.UpdateCategory;

namespace NovaCore.Product.API.Endpoints.Categories.Admin;

public sealed record UpdateCategoryRequest(
    string Name,
    string? Slug,
    string? Description,
    Guid? ParentId,
    string? ImageUrl,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateCategoryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Category API",
        "",
        "## User story",
        "As a catalog manager, I change a category or move it under another parent.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:update`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/catalog/categories/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateCategoryRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateCategoryCommand(
                id,
                request.Name,
                request.Slug,
                request.Description,
                request.ParentId,
                request.ImageUrl,
                request.SortOrder,
                request.Translations);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Categories (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Update)
        .WithSummary("Product_UpdateCategory")
        .WithDisplayName("Update Category API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
