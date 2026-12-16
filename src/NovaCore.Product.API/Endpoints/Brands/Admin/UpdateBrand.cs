using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.UpdateBrand;
using NovaCore.Product.Domain.ValueObjects;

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
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/catalog/brands/{id:guid}",
                async (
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
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_UpdateBrand")
            .WithDisplayName("Update Brand API")
            .Produces<ApiResponse<bool>>();
    }
}
