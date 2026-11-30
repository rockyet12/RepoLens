namespace RepoLens.Domain;

/// <summary>
/// A piece of text available in every supported language. Findings carry one of
/// these so a single audit can be rendered in either language without re-running
/// the rules (and without another GitHub request).
/// </summary>
public sealed record LocalizedText(string Es, string En)
{
    public string For(AppLanguage lang) => lang == AppLanguage.Spanish ? Es : En;

    public static LocalizedText Of(string es, string en) => new(es, en);
}

/// <summary>
/// The interface language of the product. Distinct from <see cref="Language"/>
/// (the analysed repository's programming language).
/// </summary>
public enum AppLanguage
{
    English,
    Spanish,
}

public static class AppLanguageExtensions
{
    public static AppLanguage Parse(string? value) =>
        string.Equals(value, "es", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(value, "es-AR", StringComparison.OrdinalIgnoreCase)
            ? AppLanguage.Spanish
            : AppLanguage.English;

    public static string ToCode(this AppLanguage language) =>
        language == AppLanguage.Spanish ? "es" : "en";
}
