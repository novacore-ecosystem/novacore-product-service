using System.Text.Json;

using MediatR;

using NovaCore.BuildingBlock.Contract.Products.Events;
using NovaCore.BuildingBlock.Messaging.Abstractions;
using NovaCore.Product.Application.Features.Products.Commands.SyncProductSearch;
using NovaCore.Product.Infrastructure.Tenancy;

namespace NovaCore.Product.Infrastructure.Messaging.Consumers;

/// <summary>
/// Keeps the search index in step with the changes this service announces
/// </summary>
public sealed class ProductSearchConsumer(
    ITenantRunner tenantRunner) : IIntegrationEventConsumer
{
    private const string _tenantHeader = "tenant-id";

    public IEnumerable<string> Topics =>
    [
        ToTopic(nameof(ProductCreatedIntegrationEvent)),
        ToTopic(nameof(ProductUpdatedIntegrationEvent)),
        ToTopic(nameof(ProductDeletedIntegrationEvent)),
    ];

    public async Task HandleAsync(
        string message,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken ct = default)
    {
        var received = JsonSerializer.Deserialize<ChangedProduct>(message)
            ?? throw new InvalidOperationException("The message is not a product change.");
        var command = new SyncProductSearchCommand(received.ProductId);

        await tenantRunner.RunAsync(
            ToTenantId(headers),
            (services, token) => services
                .GetRequiredService<ISender>()
                .Send(command, token),
            ct);
    }

    /// <summary>
    /// Names the topic of an event of this service
    /// </summary>
    /// <param name="eventName">Event name</param>
    /// <returns>The topic</returns>
    private static string ToTopic(
        string eventName) => $"{ServiceNames.Self}.{eventName.ToLowerInvariant()}";

    /// <summary>
    /// Reads the tenant of a message
    /// </summary>
    /// <param name="headers">Headers</param>
    /// <returns>Tenant id, or null for the host</returns>
    private static Guid? ToTenantId(IReadOnlyDictionary<string, string> headers)
        => Guid.TryParse(
            headers.GetValueOrDefault(_tenantHeader),
            out var tenantId)
            ? tenantId
            : null;

    private sealed record ChangedProduct(Guid ProductId);
}
