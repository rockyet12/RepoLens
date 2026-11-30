namespace RepoLens.Domain;

/// <summary>
/// Infers the primary language from file extensions. Kept deliberately simple
/// and dependency-free so it is deterministic and trivially testable.
/// </summary>
public static class LanguageDetector
{
    private static readonly Dictionary<string, Language> ExtensionMap = new(StringComparer.OrdinalIgnoreCase)
    {
        [".cs"] = Language.CSharp,
        [".csproj"] = Language.CSharp,
        [".sln"] = Language.CSharp,
        [".ts"] = Language.TypeScript,
        [".tsx"] = Language.TypeScript,
        [".js"] = Language.JavaScript,
        [".jsx"] = Language.JavaScript,
        [".mjs"] = Language.JavaScript,
        [".py"] = Language.Python,
    };

    public static IReadOnlyDictionary<Language, int> CountByLanguage(RepoSnapshot snapshot)
    {
        var counts = new Dictionary<Language, int>();

        foreach (var file in snapshot.Files)
        {
            var ext = Path.GetExtension(file.Path);
            if (!ExtensionMap.TryGetValue(ext, out var language))
                continue;

            counts[language] = counts.GetValueOrDefault(language) + 1;
        }

        return counts;
    }

    public static Language PrimaryLanguage(RepoSnapshot snapshot)
    {
        var counts = CountByLanguage(snapshot);
        if (counts.Count == 0)
            return Language.Other;

        return counts.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key).First().Key;
    }
}
