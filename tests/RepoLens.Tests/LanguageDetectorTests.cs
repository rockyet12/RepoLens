using RepoLens.Domain;

namespace RepoLens.Tests;

public class LanguageDetectorTests
{
    [Fact]
    public void Picks_the_language_with_most_files()
    {
        var snapshot = SnapshotFactory.Create(
            "src/a.cs", "src/b.cs", "src/c.cs",
            "web/app.ts", "web/util.ts");

        Assert.Equal(Language.CSharp, LanguageDetector.PrimaryLanguage(snapshot));
    }

    [Fact]
    public void Returns_other_when_no_known_extensions_exist()
    {
        var snapshot = SnapshotFactory.Create("README.md", "LICENSE", "data.json");

        Assert.Equal(Language.Other, LanguageDetector.PrimaryLanguage(snapshot));
    }

    [Fact]
    public void Counts_are_grouped_by_language()
    {
        var snapshot = SnapshotFactory.Create("a.cs", "b.ts", "c.ts", "d.py");

        var counts = LanguageDetector.CountByLanguage(snapshot);

        Assert.Equal(1, counts[Language.CSharp]);
        Assert.Equal(2, counts[Language.TypeScript]);
        Assert.Equal(1, counts[Language.Python]);
    }

    [Fact]
    public void Is_deterministic_on_ties()
    {
        var snapshot = SnapshotFactory.Create("a.cs", "b.ts");

        Assert.Equal(
            LanguageDetector.PrimaryLanguage(snapshot),
            LanguageDetector.PrimaryLanguage(snapshot));
    }
}
