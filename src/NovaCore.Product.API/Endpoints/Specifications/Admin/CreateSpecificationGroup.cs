using NovaCore.Product.Application.Features.Catalog.Commands.CreateSpecificationGroup;

namespace NovaCore.Product.API.Endpoints.Specifications.Admin;

public sealed record CreateSpecificationGroupRequest(
    string Code,
    string Name,
    string? Description,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class CreateSpecificationGroupEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Specification Group API",
        "",
        "## User story",
        "As a catalog manager, I create a group that organizes specifications.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:create`.",
        "- `code` is unique (409 when used).",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/catalog/specificationgroups", async (
            [FromBody] CreateSpecificationGroupRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateSpecificationGroupCommand(
                request.Code,
                request.Name,
                request.Description,
                request.SortOrder,
                request.Translations);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Specifications (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Create)
        .WithSummary("Product_CreateSpecificationGroup")
        .WithDisplayName("Create Specification Group API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
