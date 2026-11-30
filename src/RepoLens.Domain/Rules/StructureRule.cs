namespace RepoLens.Domain.Rules;

public sealed class StructureRule : IAuditRule
{
    public FindingCategory Category => FindingCategory.Structure;

    public RuleOutcome Evaluate(RepoSnapshot snapshot)
    {
        const int max = ScoreWeights.StructureMax;
        var points = 0;
        var findings = new List<Finding>();

        var hasSrc = snapshot.HasDirectory("src") || snapshot.HasDirectory("app") || snapshot.HasDirectory("lib");
        if (hasSrc)
            points += 6;
        else
            findings.Add(new Finding(
                "structure.no-src",
                Category,
                FindingSeverity.Medium,
                "No source folder",
                "Files are not grouped under a src/, app/ or lib/ directory.",
                "Move implementation files into a src/ folder so the project root stays readable."));

        var rootFiles = snapshot.Files.Count(f => !f.Path.Contains('/'));
        if (snapshot.FileCount == 0)
        {
            findings.Add(new Finding(
                "structure.empty",
                Category,
                FindingSeverity.High,
                "Empty repository",
                "The repository has no tracked files.",
                "Push your code — an empty repository cannot be evaluated."));
        }
        else if (rootFiles <= 15)
        {
            points += 6;
        }
        else
        {
            findings.Add(new Finding(
                "structure.flat-root",
                Category,
                FindingSeverity.Medium,
                "Crowded root directory",
                $"{rootFiles} files sit at the repository root.",
                "Group related files into folders; keep the root for entry points and metadata."));
        }

        var hasProjectManifest =
            snapshot.HasFileEndingWith(".sln") ||
            snapshot.HasFileEndingWith(".csproj") ||
            snapshot.HasFileNamed("package.json") ||
            snapshot.HasFileNamed("pyproject.toml");
        if (hasProjectManifest)
            points += 4;
        else
            findings.Add(new Finding(
                "structure.no-manifest",
                Category,
                FindingSeverity.Low,
                "No project manifest",
                "No solution, project, package.json or pyproject file was found.",
                "Add the build manifest for your stack so tooling can discover the project."));

        var hasLayeredFolders =
            snapshot.HasDirectory("src/RepoLens.Domain") ||
            snapshot.HasDirectory("src/domain") ||
            snapshot.HasDirectory("src/application") ||
            snapshot.HasDirectory("src/infrastructure") ||
            snapshot.HasDirectory("src/components") ||
            snapshot.HasDirectory("src/features");
        if (hasLayeredFolders)
            points += 4;
        else
            findings.Add(new Finding(
                "structure.no-layers",
                Category,
                FindingSeverity.Low,
                "Flat internal structure",
                "No recognizable layered or feature-based folders were detected.",
                "Split code by responsibility (domain, application, infrastructure) or by feature."));

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
