using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Migration;
using NovaCore.Product.DbMigrator.Hosting;
using NovaCore.Product.Infrastructure.Tenancy;
using NovaCore.Product.Persistence.Engine;

var environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
var configuration = ConfigurationEngine.BuildConfiguration(environmentName);
var services = ConfigurationEngine.BuildServices(configuration);
services.AddMigration(
    new ConfigurationMigrationSettings(configuration),
    workflow => workflow.OnBefore = async (context, ct) =>
    {
        // The host and every tenant database carry the same tables
        var tenantRunner = context.Services.GetRequiredService<ITenantRunner>();
        var tenantIds = await tenantRunner.ListAsync(ct);
        foreach (var tenantId in tenantIds)
        {
            await tenantRunner.RunAsync(
                tenantId,
                async (scope, token) =>
                {
                    await scope
                        .GetRequiredService<ProductDbContext>()
                        .Database
                        .MigrateAsync(token);
                },
                ct);
        }
    },
    typeof(Program).Assembly);

await using var provider = services.BuildServiceProvider();
var logger = provider.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Product.DbMigrator starting (environment: {Environment})",
    environmentName);

if (!await provider.RunMigrationsAsync())
{
    logger.LogCritical("Product.DbMigrator failed");
    return 1;
}

logger.LogInformation("Product.DbMigrator completed");
return 0;
