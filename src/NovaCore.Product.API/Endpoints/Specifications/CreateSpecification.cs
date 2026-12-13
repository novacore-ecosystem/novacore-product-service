using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.CreateSpecification;
using NovaCore.Product.Domain.Definitions.Enums;
using NovaCore.Product.Domain.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Specifications;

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
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/catalog/specifications", async (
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
        .WithTags("Specifications")
        .RequirePermissions(ProductPermissions.Catalog.Manage)
        .WithSummary("Product_CreateSpecification")
        .WithDisplayName("Create Specification API")
        .Produces<ApiResponse<Guid>>();
    }
}
