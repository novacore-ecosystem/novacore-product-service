using NovaCore.Product.Application.Abstractions.Stock;

namespace NovaCore.Product.Application.Features.Products.DTOs;

public sealed record StockDto(
    bool IsTracked,
    int? Quantity)
{
    /// <summary>
    /// Describes what is known about the stock of a variant
    /// </summary>
    /// <param name="variant">Variant</param>
    /// <param name="levels">Levels by variant id</param>
    /// <returns>The DTO; the quantity is null when not counted or not known</returns>
    public static StockDto From(
        ProductVariant variant,
        IReadOnlyDictionary<Guid, StockLevel> levels)
    {
        var level = levels.GetValueOrDefault(variant.Id);
        if (level is null)
            return new(variant.TracksStock || variant.IsBundle, null);

        return new(
            level.IsTracked,
            level.IsTracked
                ? level.Quantity
                : null);
    }
}
