using System.Text.RegularExpressions;

namespace NovaCore.Product.Domain.RegexPatterns;

internal static partial class CodePattern
{
    /// <summary>
    /// Lowercase segments joined by dots, underscores or hyphens.
    /// </summary>
    /// <returns>The expression</returns>
    [GeneratedRegex(
        "^[a-z0-9]+([._-][a-z0-9]+)*$",
        RegexOptions.CultureInvariant,
        matchTimeoutMilliseconds: 250)]
    /// <summary>
    /// Pattern a code must match.
    /// </summary>
    /// <returns>The pattern</returns>
    internal static partial Regex Value();
}
