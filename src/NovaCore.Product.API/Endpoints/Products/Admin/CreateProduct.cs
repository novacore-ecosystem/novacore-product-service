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
        "As a catalog manager, I create a product, optionally with its first variant.",
        "",
        "## Notes",
        "- Requires permission `product-service:products:create`.",
        "- `product` holds name, kind, summary, description, brand, sort order, SEO and translations. `slug` is optional (409 when used).",
        "- Send `variant` for a full first variant, or `price`, `currency` and `tracksStock` for a simple one. The product starts as a draft.",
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
        .RequirePermissions(ProductPermissions.Product.Create)
        .WithSummary("Product_CreateProduct")
        .WithDisplayName("Create Product API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
