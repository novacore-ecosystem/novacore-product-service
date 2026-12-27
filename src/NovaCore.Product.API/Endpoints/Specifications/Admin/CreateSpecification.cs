using NovaCore.Product.Application.Features.Catalog.Commands.CreateSpecification;
using NovaCore.Product.Domain.Definitions.Enums;

namespace NovaCore.Product.API.Endpoints.Specifications.Admin;

public sealed record CreateSpecificationRequest(
    Guid GroupId,
    string Code,
    AttributeDataType DataType,
    string Name,
    string? Description,
    string? Unit,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class CreateSpecificationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Specification API",
        "",
        "## User story",
        "As a catalog manager, I define a specification that products can fill, such as weight or color.",
        "",
        "## Notes",
        "- Requires permission `product-service:catalogs:create`.",
        "- `code` is unique (409 when used). `dataType` fixes how its values are read.",
        "",
        "## Values",
        "- `dataType`: `Text` | `Number` | `Decimal` | `Boolean` | `Date`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/catalog/specifications", async (
            [FromBody] CreateSpecificationRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateSpecificationCommand(
                request.GroupId,
                request.Code,
                request.DataType,
                request.Name,
                request.Description,
                request.Unit,
                request.SortOrder,
                request.Translations);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Specifications (Admin)")
        .RequirePermissions(ProductPermissions.Catalog.Create)
        .WithSummary("Product_CreateSpecification")
        .WithDisplayName("Create Specification API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
