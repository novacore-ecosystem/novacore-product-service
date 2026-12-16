using NovaCore.Product.Application.Common.Permissions;
using NovaCore.Product.Application.Features.Catalog.Commands.CreateOption;
using NovaCore.Product.Domain.ValueObjects;

namespace NovaCore.Product.API.Endpoints.Options.Admin;

public sealed record CreateOptionRequest(
    string Code,
    string Name,
    string? Description,
    int SortOrder,
    Dictionary<string, Translation>? Translations,
    IReadOnlyList<OptionValueInput>? Values);

public sealed class CreateOptionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/catalog/options",
                async (
                    [FromBody] CreateOptionRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateOptionCommand(
                        request.Code,
                        request.Name,
                        request.Description,
                        request.SortOrder,
                        request.Translations,
                        request.Values);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Options (Admin)")
            .RequirePermissions(ProductPermissions.Catalog.Manage)
            .WithSummary("Product_CreateOption")
            .WithDisplayName("Create Option API")
            .Produces<ApiResponse<Guid>>();
    }
}
