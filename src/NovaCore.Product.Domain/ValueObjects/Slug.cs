using NovaCore.Product.Domain.RegexPatterns;

namespace NovaCore.Product.Domain.ValueObjects;

public sealed class Slug : StringValueObject
{
    /// <summary>Longest slug</summary>
    public const int MaxLength = 200;

    private Slug(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a slug, lowercased
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>The slug</returns>
    public static Slug Create(string? value)
    {
        if (!IsValid(value))
            throw ExceptionFactory.InvalidFormat($"Slug must be lowercase kebab-case of at most {MaxLength} characters.");

        return new Slug(Normalize(value!));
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

        return normalized.Length <= MaxLength && SlugPattern.Value()
            .IsMatch(normalized);
    }

    /// <summary>
    /// Trims and lowercases
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>The normalized text</returns>
    private static string Normalize(
        string value) => value.Trim().ToLowerInvariant();
}
