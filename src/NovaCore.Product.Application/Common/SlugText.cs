using System.Globalization;
using System.Text;

namespace NovaCore.Product.Application.Common;

internal static class SlugText
{
    private const int _suffixLength = 6;
    private const int _maxLength = 200;

    /// <summary>
    /// Takes the given slug, or makes one out of the name
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="name">Name</param>
    /// <returns>The slug</returns>
    internal static string Choose(
        string? slug,
        string? name)
    {
        var text = string.IsNullOrWhiteSpace(slug)
            ? FromName(name)
            : slug;

        return text;
    }

    /// <summary>
    /// Makes a slug different from the one already taken
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <returns>The slug</returns>
    internal static string Vary(string slug)
    {
        var suffix = Guid.NewGuid().ToString("N")[.._suffixLength];
        var room = _maxLength - _suffixLength - 1;
        var head = slug.Length > room
            ? slug[..room].TrimEnd('-')
            : slug;

        return $"{head}-{suffix}";
    }

    /// <summary>
    /// Writes a name with plain letters, digits and hyphens
    /// </summary>
    /// <param name="name">Name</param>
    /// <returns>The text</returns>
    internal static string FromName(string? name)
    {
        var decomposed = (name ?? string.Empty)
            .ToLowerInvariant()
            .Replace('đ', 'd')
            .Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();
        foreach (var letter in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(letter) == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsAsciiLetterOrDigit(letter))
                builder.Append(letter);
            else if (builder.Length > 0 && builder[^1] != '-')
                builder.Append('-');
        }

        var text = builder
            .ToString()
            .Trim('-');
        if (text.Length == 0)
            return "item";

        return text.Length > _maxLength
            ? text[.._maxLength].TrimEnd('-')
            : text;
    }
}
