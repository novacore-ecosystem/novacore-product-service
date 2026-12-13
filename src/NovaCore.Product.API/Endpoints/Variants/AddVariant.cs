using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Products.Commands.AddVariant;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Variants;

public sealed class AddVariantEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/products/{id:guid}/variants", async (
            [FromRoute] Guid id,
            [FromBody] VariantData request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new AddVariantCommand(id, request);
            var variantId = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(variantId);
        })
        .WithTags("Variants")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_AddVariant")
        .WithDisplayName("Add Variant API")
        .Produces<ApiResponse<Guid>>();
    }
}
