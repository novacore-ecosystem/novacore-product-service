using NovaCore.BuildingBlock.Search;
using NovaCore.BuildingBlock.Search.Configuration;
using NovaCore.Product.Application.Abstractions.Search;

namespace NovaCore.Product.Infrastructure.Search;

public static class SearchExtensions
{
    /// <summary>
    /// Registers how products are searched.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddSearch(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(SearchSettings.Section);
        var settings = section.Get<SearchSettings>() ?? new();
        if (!settings.Enabled)
        {
            services.AddScoped<IProductSearch, DatabaseProductSearch>();
            services.AddScoped<IProductSearchIndex, NoProductSearchIndex>();
            return services;
        }

        var options = new ElasticsearchOptions
        {
            Url = settings.Url,
            Username = settings.Username,
            Password = settings.Password,
        };
        services.Configure<SearchSettings>(section);
        services.AddElasticsearchClient(options);
        services.AddScoped<ElasticProductSearch>();
        services.AddScoped<IProductSearch>(x => x.GetRequiredService<ElasticProductSearch>());
        services.AddScoped<IProductSearchIndex>(x => x.GetRequiredService<ElasticProductSearch>());

        return services;
    }

    /// <summary>
    /// Whether Elasticsearch is in use.
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>True when enabled</returns>
    internal static bool IsEnabled(IConfiguration configuration)
        => configuration.GetValue<bool>($"{SearchSettings.Section}:{nameof(SearchSettings.Enabled)}");
}
