using Grpc.Core;

using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Contract.Grpc.Inventory.V1;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.Product.Application.Abstractions.Stock;

namespace NovaCore.Product.Infrastructure.Stock;

/// <summary>
/// Asks the inventory service; a product page still shows when it does not answer
/// </summary>
public sealed class InventoryStockReader(
    InventoryGrpcService.InventoryGrpcServiceClient client,
    ICurrentTenant currentTenant,
    IOptions<StockSettings> settings,
    ILogger<InventoryStockReader> logger) : IStockReader
{
    public async Task<IReadOnlyDictionary<Guid, StockLevel>> ReadAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default)
    {
        var levels = new Dictionary<Guid, StockLevel>();
        if (variantIds.Count == 0) return levels;

        var request = new GetProductsStockRequest();
        var ids = variantIds
            .Select(x => x.ToString());
        request.VariantIds.AddRange(ids);

        try
        {
            var deadline = DateTime.UtcNow.AddSeconds(
                settings.Value.TimeoutSeconds);
            var response = await client.GetProductsStockAsync(
                request,
                ToHeaders(),
                deadline,
                ct);
            foreach (var item in response.Items)
                levels[Guid.Parse(item.VariantId)] = new StockLevel(
                    item.TotalQuantity,
                    !item.IsUntracked);
        }
        catch (RpcException exception)
        {
            logger.LogWarning(exception, "Stock could not be read from the inventory service.");
        }

        return levels;
    }

    /// <summary>
    /// Names this service and the tenant asked about
    /// </summary>
    /// <returns>The call headers</returns>
    private Metadata ToHeaders()
    {
        var headers = new Metadata { { HeaderKeyConstant.ServiceKey, settings.Value.ServiceKey } };
        if (currentTenant.Id is not null)
            headers.Add(
                HeaderKeyConstant.TenantId.ToLowerInvariant(),
                currentTenant.Id.Value.ToString());

        return headers;
    }
}
