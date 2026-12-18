using NovaCore.Product.Application.Features.Products.Commands.SetProductMedia;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductMediaRequest(IReadOnlyList<MediaData>? Media);

public sealed class SetProductMediaEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Product Media API",
        "",
        "## User story",
        "As a user with the right permission, I can set product media.",
        "",
        "## Notes",
        "- Requires permission `product:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/products/{id:guid}/media", async (
            [FromRoute] Guid id,
            [FromBody] SetProductMediaRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetProductMediaCommand(
                id,
                request.Media ?? []);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_SetProductMedia")
        .WithDisplayName("Set Product Media API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
