using NovaCore.BuildingBlock.Contract.Grpc.Inventory.V1;
using NovaCore.BuildingBlock.Grpc.Client;
using NovaCore.Product.Application.Abstractions.Stock;

namespace NovaCore.Product.Infrastructure.Stock;

public static class StockExtensions
{
    /// <summary>
    /// Registers how stock is read
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddStock(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(StockSettings.Section);
        var settings = section.Get<StockSettings>() ?? new();
        if (!settings.Enabled)
        {
            services.AddScoped<IStockReader, NoStockReader>();
            return services;
        }

        if (!IsComplete(settings))
            throw new InvalidOperationException("Inventory needs an http or https Address and a ServiceKey, or Inventory:Enabled set to false.");

        services.Configure<StockSettings>(section);
        services.AddGrpcClient<InventoryGrpcService.InventoryGrpcServiceClient>(
            new Uri(settings.Address));
        services.AddScoped<IStockReader, InventoryStockReader>();

        return services;
    }

    /// <summary>
    /// Whether the enabled lookup can reach the inventory service
    /// </summary>
    /// <param name="settings">Settings</param>
    /// <returns>True when complete</returns>
    private static bool IsComplete(StockSettings settings)
        => IsHttpUrl(settings.Address)
            && !string.IsNullOrWhiteSpace(settings.ServiceKey);

    /// <summary>
    /// Whether an address is an HTTP URL
    /// </summary>
    /// <param name="address">Address</param>
    /// <returns>True for http and https</returns>
    private static bool IsHttpUrl(string address)
        => Uri.TryCreate(
            address,
            UriKind.Absolute,
            out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}
