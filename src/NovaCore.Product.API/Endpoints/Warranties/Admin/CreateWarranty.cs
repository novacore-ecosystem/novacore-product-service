using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.CreateWarranty;
using NovaCore.Product.Domain.Definitions.Enums;
using NovaCore.Product.Domain.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Warranties.Admin;

public sealed record CreateWarrantyRequest(
    string Name,
    string? Description,
    WarrantyType Type,
    int Duration,
    DurationUnit DurationUnit,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class CreateWarrantyEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/catalog/warranties",
                async (
                    [FromBody] CreateWarrantyRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateWarrantyCommand(
                        request.Name,
                        request.Description,
                        request.Type,
                        request.Duration,
                        request.DurationUnit,
                        request.SortOrder,
                        request.Translations);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Warranties (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_CreateWarranty")
            .WithDisplayName("Create Warranty API")
            .Produces<ApiResponse<Guid>>();
    }
}
