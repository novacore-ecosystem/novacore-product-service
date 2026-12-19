using System.Text.Json;

using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace NovaCore.Product.Persistence.Configs;

internal static class JsonConversion
{
    /// <summary>
    /// Stores a value as a JSON column, compared by its JSON text
    /// </summary>
    /// <param name="property">Property</param>
    /// <returns>The same property</returns>
    internal static PropertyBuilder<TValue> HasJsonColumn<TValue>(
        this PropertyBuilder<TValue> property)
    {
        var comparer = new ValueComparer<TValue>(
            (left, right) => Write(left) == Write(right),
            value => Write(value).GetHashCode(),
            value => Read<TValue>(Write(value)));
        property
            .HasConversion(
                value => Write(value),
                json => Read<TValue>(json),
                comparer)
            .HasColumnType("jsonb");

        return property;
    }

    /// <summary>
    /// Turns a value into JSON
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>The text</returns>
    private static string Write<TValue>(
        TValue value) => JsonSerializer.Serialize(value);

    /// <summary>
    /// Reads a value from JSON
    /// </summary>
    /// <param name="json">Json</param>
    /// <returns>The value</returns>
    private static TValue Read<TValue>(
        string json) => JsonSerializer.Deserialize<TValue>(json)!;
}
