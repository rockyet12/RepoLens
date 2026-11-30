namespace RepoLens.Domain.Rules;

public sealed class DocumentationRule : IAuditRule
{
    public FindingCategory Category => FindingCategory.Documentation;

    public RuleOutcome Evaluate(RepoSnapshot snapshot)
    {
        const int max = ScoreWeights.DocumentationMax;
        var points = 0;
        var findings = new List<Finding>();

        var hasReadme = snapshot.HasFileNamed("README.md") || snapshot.HasFileNamed("readme.md");
        if (hasReadme)
            points += 8;
        else
            findings.Add(new Finding(
                "docs.no-readme",
                Category,
                FindingSeverity.High,
                "No README",
                "The repository has no README.",
                "Add a README explaining what the project does, how to run it and what it demonstrates."));

        if (snapshot.HasFileNamed("LICENSE") || snapshot.HasFileNamed("LICENSE.md"))
            points += 4;
        else
            findings.Add(new Finding(
                "docs.no-license",
                Category,
                FindingSeverity.Low,
                "No license",
                "No LICENSE file was found.",
                "Pick a license (MIT is a safe default) so others know how they may use the code."));

        if (snapshot.HasDirectory("docs") || snapshot.HasFileNamed("ARCHITECTURE.md") || snapshot.HasFileNamed("CONTRIBUTING.md"))
            points += 4;
        else
            findings.Add(new Finding(
                "docs.no-guides",
                Category,
                FindingSeverity.Low,
                "No extended docs",
                "There is no docs/ folder, ARCHITECTURE.md or CONTRIBUTING.md.",
                "Document the architecture and how to contribute; it signals maintainability."));

        var hasEnvExample = snapshot.HasFileNamed(".env.example") || snapshot.HasFileNamed(".env.sample");
        if (hasEnvExample)
            points += 4;
        else
            findings.Add(new Finding(
                "docs.no-env-example",
                Category,
                FindingSeverity.Low,
                "No environment template",
                "There is no .env.example documenting required settings.",
                "Ship a .env.example so a new contributor can run the project without guessing."));

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
