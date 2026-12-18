using NovaCore.Product.Application.Features.Catalog.Commands.UpdateWarranty;
using NovaCore.Product.Domain.Definitions.Enums;

namespace NovaCore.Product.API.Endpoints.Warranties.Admin;

public sealed record UpdateWarrantyRequest(
    string Name,
    string? Description,
    WarrantyType Type,
    int Duration,
    DurationUnit DurationUnit,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class UpdateWarrantyEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Warranty API",
        "",
        "## User story",
        "As a user with the right permission, I can update warranty.",
        "",
        "## Notes",
        "- Requires permission `product-catalog:manage`.",
        "- Route values: `id`.",
        "",
        "## Values",
        "- `type`: `Manufacturer` | `Seller` | `Distributor` | `Extended`",
        "- `durationUnit`: `Day` | `Month` | `Year`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/catalog/warranties/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateWarrantyRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateWarrantyCommand(
                id,
                request.Name,
                request.Description,
                request.Type,
                request.Duration,
                request.DurationUnit,
                request.SortOrder,
                request.Translations);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Warranties (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_UpdateWarranty")
        .WithDisplayName("Update Warranty API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
