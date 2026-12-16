namespace NovaCore.Product.Application.Features.Products.Common;

internal static class Localized
{
    /// <summary>
    /// Takes the translated text when there is one
    /// </summary>
    /// <param name="translations">Translations</param>
    /// <param name="language">Language code</param>
    /// <param name="original">Text of the default language</param>
    /// <param name="select">Field of the translation</param>
    /// <returns>The text</returns>
    internal static string Text(
        IReadOnlyDictionary<string, Translation> translations,
        string? language,
        string original,
        Func<Translation, string?> select)
    {
        if (language is null || !translations.TryGetValue(language.ToLowerInvariant(), out var translation))
            return original;

        var text = select(translation);

        return string.IsNullOrWhiteSpace(text)
            ? original
            : text;
    }
}
