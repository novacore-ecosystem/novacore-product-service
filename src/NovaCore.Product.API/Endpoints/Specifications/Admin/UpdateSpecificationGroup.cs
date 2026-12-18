using NovaCore.Product.Application.Features.Catalog.Commands.UpdateSpecificationGroup;

namespace NovaCore.Product.API.Endpoints.Specifications.Admin;

public sealed record UpdateSpecificationGroupRequest(
    string Name,
    string? Description,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateSpecificationGroupEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Specification Group API",
        "",
        "## User story",
        "As a user with the right permission, I can update specification group.",
        "",
        "## Notes",
        "- Requires permission `product-catalog:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/catalog/specificationgroups/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateSpecificationGroupRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateSpecificationGroupCommand(
                id,
                request.Name,
                request.Description,
                request.SortOrder,
                request.Translations);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Specifications (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_UpdateSpecificationGroup")
        .WithDisplayName("Update Specification Group API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
