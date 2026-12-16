using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.CreateTag;
using NovaCore.Product.Domain.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Tags.Admin;

public sealed record CreateTagRequest(
    string Name,
    string? Slug,
    string? Description,
    string? Color,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class CreateTagEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/catalog/tags",
                async (
                    [FromBody] CreateTagRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateTagCommand(
                        request.Name,
                        request.Slug,
                        request.Description,
                        request.Color,
                        request.SortOrder,
                        request.Translations);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Tags (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_CreateTag")
            .WithDisplayName("Create Tag API")
            .Produces<ApiResponse<Guid>>();
    }
}
