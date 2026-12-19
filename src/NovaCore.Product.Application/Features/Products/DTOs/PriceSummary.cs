namespace NovaCore.Product.Application.Features.Products.DTOs;

public sealed record PriceSummary(
    decimal? Price,
    decimal? CompareAtPrice,
    string Currency,
    decimal? MinPrice,
    decimal? MaxPrice,
    string ImageUrl)
{
    /// <summary>
    /// Summarizes what a list shows of a product
    /// </summary>
    /// <param name="product">Product</param>
    /// <returns>Price of the default variant, the range of the active ones and the picture</returns>
    public static PriceSummary From(ProductItem product)
    {
        var shown = product.Variants.FirstOrDefault(x => x.IsDefault && x.IsActive)
            ?? product.Variants
                .OrderBy(x => x.SortOrder)
                .FirstOrDefault(x => x.IsActive);
        var prices = product.Variants
            .Where(x => x.IsActive && x.Price is not null)
            .Select(x => x.Price!.Value)
            .ToList();
        var picture = product.Media
            .OrderByDescending(x => x.IsPrimary)
            .ThenBy(x => x.SortOrder)
            .FirstOrDefault(x => x.Type == MediaType.Image);

        return new(
            shown?.Price,
            shown?.CompareAtPrice,
            shown?.Currency ?? string.Empty,
            prices.Count == 0 ? null : prices.Min(),
            prices.Count == 0 ? null : prices.Max(),
            picture is null
                ? string.Empty
                : ToThumbnail(picture));
    }

    /// <summary>
    /// Picks the picture shown in lists
    /// </summary>
    /// <param name="media">Media</param>
    /// <returns>Its address, or empty</returns>
    private static string ToThumbnail(ProductMedia media)
        => media.ThumbnailUrl.Length > 0
            ? media.ThumbnailUrl
            : media.Url;
}
