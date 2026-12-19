using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Product.Domain.Common;

internal static class Translations
{
    /// <summary>
    /// Checks the languages and names of translations
    /// </summary>
    /// <param name="values">Translations by language</param>
    /// <returns>The translations with lowercase languages</returns>
    internal static Dictionary<string, Translation> Normalize(
        IReadOnlyDictionary<string, Translation>? values)
    {
        var result = new Dictionary<string, Translation>(
            StringComparer.Ordinal);
        foreach (var (language, translation) in values ?? new Dictionary<string, Translation>())
        {
            var code = language.Trim().ToLowerInvariant();
            if (!LanguageCodeConstant.SupportedLanguages.Contains(code))
                throw ExceptionFactory.InvalidFormat($"Language '{language}' is not supported.");
            if (string.IsNullOrWhiteSpace(translation.Name))
                throw ExceptionFactory.RequiredField($"The '{code}' translation needs a name.");

            result[code] = translation;
        }

        return result;
    }
}
