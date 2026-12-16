using System.Globalization;
using System.Text;

namespace NovaCore.Product.Application.Common;

internal static class SlugText
{
    private const int _suffixLength = 6;

    /// <summary>
    /// Takes the given slug, or makes one out of the name
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="name">Name</param>
    /// <returns>The slug</returns>
    internal static Slug Choose(
        string? slug,
        string? name)
    {
        var text = string.IsNullOrWhiteSpace(slug)
            ? FromName(name)
            : slug;

        return Slug.Create(text);
    }

    /// <summary>
    /// Makes a slug different from the one already taken
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <returns>The slug</returns>
    internal static Slug Vary(Slug slug)
    {
        var suffix = Guid.NewGuid().ToString("N")[.._suffixLength];
        var room = Slug.MaxLength - _suffixLength - 1;
        var head = slug.Value.Length > room
            ? slug.Value[..room].TrimEnd('-')
            : slug.Value;

        return Slug.Create($"{head}-{suffix}");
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

        return text.Length > Slug.MaxLength
            ? text[..Slug.MaxLength].TrimEnd('-')
            : text;
    }
}
