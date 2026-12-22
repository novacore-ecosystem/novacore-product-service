using NovaCore.Product.Application.Features.Catalog.Commands.CreateBrand;

namespace NovaCore.Product.API.Endpoints.Brands.Admin;

public sealed record CreateBrandRequest(
    string Name,
    string? Slug,
    string? Description,
    string? LogoUrl,
    string? Website,
    string? Country,
    bool IsFeatured,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class CreateBrandEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Brand API",
        "",
        "## User story",
        "As a catalog manager, I add a brand.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:manage`.",
        "- `slug` is optional and generated from `name` when empty; a slug already used returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/catalog/brands", async (
            [FromBody] CreateBrandRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateBrandCommand(
                request.Name,
                request.Slug,
                request.Description,
                request.LogoUrl,
                request.Website,
                request.Country,
                request.IsFeatured,
                request.SortOrder,
                request.Translations);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Brands (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_CreateBrand")
        .WithDisplayName("Create Brand API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
