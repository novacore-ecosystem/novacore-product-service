using NovaCore.Product.Application.Features.Catalog.Commands.UpdateSpecification;

namespace NovaCore.Product.API.Endpoints.Specifications.Admin;

public sealed record UpdateSpecificationRequest(
    Guid GroupId,
    string Name,
    string? Description,
    string? Unit,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateSpecificationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Specification API",
        "",
        "## User story",
        "As a catalog manager, I change a specification's name, unit, group or order.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:manage`.",
        "- Route values: `id`.",
        "- The code and data type cannot change.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/catalog/specifications/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateSpecificationRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateSpecificationCommand(
                id,
                request.GroupId,
                request.Name,
                request.Description,
                request.Unit,
                request.SortOrder,
                request.Translations);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Specifications (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_UpdateSpecification")
        .WithDisplayName("Update Specification API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
