using NovaCore.Product.Application.Abstractions.Search;

namespace NovaCore.Product.Application.Features.Products.Commands.RebuildSearchIndex;

public sealed class RebuildSearchIndexHandler(
    IProductSearchIndex searchIndex) : ICommandHandler<RebuildSearchIndexCommand, int>
{
    public async Task<int> Handle(
        RebuildSearchIndexCommand request,
        CancellationToken ct = default)
    {
        return await searchIndex.RebuildAsync(ct);
    }
}
