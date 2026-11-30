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
            findings.Add(FindingFactory.Create(
                "hygiene.no-gitignore",
                Category,
                FindingSeverity.Medium,
                LocalizedText.Of("Sin .gitignore", "No .gitignore"),
                LocalizedText.Of(
                    "Los artefactos de build y secretos podrían commitearse por accidente.",
                    "Build output and secrets may be committed by accident."),
                LocalizedText.Of(
                    "Agregá un .gitignore acorde a tu stack y a tu IDE.",
                    "Add a .gitignore for your stack and IDE files.")));

        if (snapshot.HasFileNamed(".editorconfig"))
            points += 2;
        else
            findings.Add(FindingFactory.Create(
                "hygiene.no-editorconfig",
                Category,
                FindingSeverity.Low,
                LocalizedText.Of("Sin .editorconfig", "No .editorconfig"),
                LocalizedText.Of(
                    "Las reglas de formato no se comparten entre editores.",
                    "Formatting rules are not shared across editors."),
                LocalizedText.Of(
                    "Agregá un .editorconfig para mantener el formato consistente.",
                    "Add an .editorconfig to keep formatting consistent.")));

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
            findings.Add(FindingFactory.Create(
                "hygiene.build-artifacts",
                Category,
                FindingSeverity.Medium,
                LocalizedText.Of("Artefactos de build versionados", "Committed build artifacts"),
                LocalizedText.Of(
                    $"Hay {noisy} archivos bajo node_modules/bin/obj versionados.",
                    $"{noisy} files under node_modules/bin/obj are tracked."),
                LocalizedText.Of(
                    "Sacá los artefactos de build del control de versiones y agregalos al .gitignore.",
                    "Remove build artifacts from version control and ignore them.")));
        }

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
