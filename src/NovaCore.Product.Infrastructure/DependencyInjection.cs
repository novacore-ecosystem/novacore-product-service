using NovaCore.BuildingBlock.Infrastructure.Extensions;
using NovaCore.Product.Application.Common;
using NovaCore.Product.Infrastructure.Messaging;
using NovaCore.Product.Infrastructure.Search;
using NovaCore.Product.Infrastructure.Stock;

namespace NovaCore.Product.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers events, stock lookup and search
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ProductSettings>(
            configuration.GetSection(ProductSettings.Section));
        services
            .AddAppLogger()
            .AddMessaging(configuration)
            .AddStock(configuration)
            .AddSearch(configuration);

        return services;
    }
}
