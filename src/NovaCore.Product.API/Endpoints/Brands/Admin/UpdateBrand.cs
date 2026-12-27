using NovaCore.Product.Application.Features.Catalog.Commands.UpdateBrand;

namespace NovaCore.Product.API.Endpoints.Brands.Admin;

public sealed record UpdateBrandRequest(
    string Name,
    string? Slug,
    string? Description,
    string? LogoUrl,
    string? Website,
    string? Country,
    bool IsFeatured,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateBrandEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Brand API",
        "",
        "## User story",
        "As a catalog manager, I change a brand.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:update`.",
        "- Route values: `id`.",
        "- A slug used by another brand returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/catalog/brands/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateBrandRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateBrandCommand(
                id,
                request.Name,
                request.Slug,
                request.Description,
                request.LogoUrl,
                request.Website,
                request.Country,
                request.IsFeatured,
                request.SortOrder,
                request.Translations);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Brands (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Update)
        .WithSummary("Product_UpdateBrand")
        .WithDisplayName("Update Brand API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
