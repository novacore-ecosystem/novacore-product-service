namespace NovaCore.Product.Infrastructure.Stock;

public sealed class StockSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Inventory";

    /// <summary>Whether stock is read from the inventory service; off shows no quantities.</summary>
    public bool Enabled { get; set; }
    /// <summary>gRPC address of the inventory service.</summary>
    public string Address { get; set; } = string.Empty;
    /// <summary>Key this service proves itself with.</summary>
    public string ServiceKey { get; set; } = string.Empty;
    /// <summary>Longest wait for an answer, in seconds.</summary>
    public int TimeoutSeconds { get; set; } = 3;
}
