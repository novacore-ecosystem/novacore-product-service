using System.Text.RegularExpressions;

namespace NovaCore.Product.Domain.RegexPatterns;

internal static partial class SlugPattern
{
    /// <summary>
    /// Lowercase words and digits joined by single hyphens.
    /// </summary>
    /// <returns>The expression</returns>
    [GeneratedRegex(
        "^[a-z0-9]+(-[a-z0-9]+)*$",
        RegexOptions.CultureInvariant,
        matchTimeoutMilliseconds: 250)]
    internal static partial Regex Value();
}
