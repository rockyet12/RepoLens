namespace RepoLens.Domain.Rules;

public sealed class HygieneRule : IAuditRule
{
    public FindingCategory Category => FindingCategory.Hygiene;

    public RuleOutcome Evaluate(RepoSnapshot snapshot)
    {
        const int max = ScoreWeights.HygieneMax;
        var points = 0;
        var findings = new List<Finding>();

        if (snapshot.HasFileNamed(".gitignore"))
            points += 3;
        else
            findings.Add(new Finding(
                "hygiene.no-gitignore",
                Category,
                FindingSeverity.Medium,
                "No .gitignore",
                "Build output and secrets may be committed by accident.",
                "Add a .gitignore for your stack and IDE files."));

        if (snapshot.HasFileNamed(".editorconfig"))
            points += 2;
        else
            findings.Add(new Finding(
                "hygiene.no-editorconfig",
                Category,
                FindingSeverity.Low,
                "No .editorconfig",
                "Formatting rules are not shared across editors.",
                "Add an .editorconfig to keep formatting consistent."));

        var noisy = snapshot.Files.Count(f =>
            f.Path.Contains("node_modules/", StringComparison.OrdinalIgnoreCase) ||
            f.Path.Contains("/bin/", StringComparison.OrdinalIgnoreCase) ||
            f.Path.Contains("/obj/", StringComparison.OrdinalIgnoreCase));
        if (snapshot.FileCount == 0)
        {
            // Nothing to clean up, but nothing earned either.
        }
        else if (noisy == 0)
        {
            points += 2;
        }
        else
        {
            findings.Add(new Finding(
                "hygiene.build-artifacts",
                Category,
                FindingSeverity.Medium,
                "Committed build artifacts",
                $"{noisy} files under node_modules/bin/obj are tracked.",
                "Remove build artifacts from version control and ignore them."));
        }

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
