using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.CreateCollection;
using NovaCore.Product.Domain.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Collections.Admin;

public sealed record CreateCollectionRequest(
    string Name,
    string? Slug,
    string? Description,
    string? BannerUrl,
    DateTime? StartAt,
    DateTime? EndAt,
    int SortOrder,
    Dictionary<string, Translation>? Translations);

public sealed class CreateCollectionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/catalog/collections",
                async (
                    [FromBody] CreateCollectionRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateCollectionCommand(
                        request.Name,
                        request.Slug,
                        request.Description,
                        request.BannerUrl,
                        request.StartAt,
                        request.EndAt,
                        request.SortOrder,
                        request.Translations);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Collections (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_CreateCollection")
            .WithDisplayName("Create Collection API")
            .Produces<ApiResponse<Guid>>();
    }
}
