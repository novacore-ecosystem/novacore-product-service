using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.SetProductCategories;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record SetProductCategoriesRequest(
    IReadOnlyList<Guid>? CategoryIds);

public sealed class SetProductCategoriesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/products/{id:guid}/categories",
                async (
                    [FromRoute] Guid id,
                    [FromBody] SetProductCategoriesRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetProductCategoriesCommand(
                        id,
                        request.CategoryIds ?? []);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Products (Admin)")
            .RequirePermissions(ProductPermissions.Product.Manage)
            .WithSummary("Product_SetProductCategories")
            .WithDisplayName("Set Product Categories API")
            .Produces<ApiResponse<bool>>();
    }
}
