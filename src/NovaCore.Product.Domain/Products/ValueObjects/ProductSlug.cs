using System.Text.RegularExpressions;

namespace NovaCore.Product.Domain.Products.ValueObjects;

public sealed partial class ProductSlug : StringValueObject
{
    /// <summary>Longest slug</summary>
    public const int MaxLength = 200;

    private ProductSlug(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a slug, lowercased
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>The slug</returns>
    public static ProductSlug Create(string? value)
    {
        if (!IsValid(value))
            throw ExceptionFactory.InvalidFormat($"Slug must be lowercase kebab-case of at most {MaxLength} characters.");

        return new ProductSlug(Normalize(value!));
    }

    /// <summary>
    /// Whether the text can be a slug
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>True when usable</returns>
    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var normalized = Normalize(value);

        return normalized.Length <= MaxLength && Pattern()
            .IsMatch(normalized);
    }

    /// <summary>
    /// Trims and lowercases
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>The normalized text</returns>
    private static string Normalize(
        string value) => value.Trim().ToLowerInvariant();

    [GeneratedRegex(
        "^[a-z0-9]+(-[a-z0-9]+)*$",
        RegexOptions.CultureInvariant,
        matchTimeoutMilliseconds: 250)]
    private static partial Regex Pattern();
}
