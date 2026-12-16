using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.UpdateCategory;
using NovaCore.Product.Domain.ValueObjects;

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
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/catalog/categories/{id:guid}",
                async (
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
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_UpdateCategory")
            .WithDisplayName("Update Category API")
            .Produces<ApiResponse<bool>>();
    }
}
