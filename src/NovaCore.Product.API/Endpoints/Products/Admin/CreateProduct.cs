using NovaCore.Product.Application.Features.Products.Commands.CreateProduct;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Products.Admin;

public sealed record CreateProductRequest(
    ProductData Product,
    string? Slug,
    decimal? Price,
    string? Currency,
    bool? TracksStock,
    VariantData? Variant);

public sealed class CreateProductEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Product API",
        "",
        "## User story",
        "As a user with the right permission, I can create product.",
        "",
        "## Notes",
        "- Requires permission `product:manage`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/products", async (
            [FromBody] CreateProductRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateProductCommand(
                request.Product,
                request.Slug,
                request.Price,
                request.Currency,
                request.TracksStock,
                request.Variant);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Products (Admin)")
        .RequirePermissions(ProductPermissions.Product.Manage)
        .WithSummary("Product_CreateProduct")
        .WithDisplayName("Create Product API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
