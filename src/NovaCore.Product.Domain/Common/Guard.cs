namespace NovaCore.Product.Domain.Common;

internal static class Guard
{
    /// <summary>Longest web address</summary>
    internal const int MaxUrlLength = 2000;

    /// <summary>
    /// Trims a text that must have a value and fit a length
    /// </summary>
    /// <param name="value">Text</param>
    /// <param name="maxLength">Longest allowed length</param>
    /// <param name="name">Field name for the error</param>
    /// <returns>The trimmed text</returns>
    internal static string Required(
        string? value,
        int maxLength,
        string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw ExceptionFactory.RequiredField($"{name} cannot be empty.");

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
            throw ExceptionFactory.ValueTooLarge($"{name} cannot exceed {maxLength} characters.");

        return trimmed;
    }

    /// <summary>
    /// Trims an optional text that must fit a length
    /// </summary>
    /// <param name="value">Text</param>
    /// <param name="maxLength">Longest allowed length</param>
    /// <param name="name">Field name for the error</param>
    /// <returns>The trimmed text, empty when there is none</returns>
    internal static string Optional(
        string? value,
        int maxLength,
        string name)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        if (trimmed.Length > maxLength)
            throw ExceptionFactory.ValueTooLarge($"{name} cannot exceed {maxLength} characters.");

        return trimmed;
    }

    /// <summary>
    /// Trims an optional web address
    /// </summary>
    /// <param name="value">Address</param>
    /// <param name="name">Field name for the error</param>
    /// <returns>The address, empty when there is none</returns>
    internal static string Url(
        string? value,
        string name)
    {
        var url = Optional(
            value,
            MaxUrlLength,
            name);
        if (url.Length > 0 && !IsWebAddress(url))
            throw ExceptionFactory.InvalidFormat($"{name} must be an http or https address.");

        return url;
    }

    /// <summary>
    /// Whether the text is a web address
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>True for http or https</returns>
    private static bool IsWebAddress(string value)
        => Uri.TryCreate(
            value,
            UriKind.Absolute,
            out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}
