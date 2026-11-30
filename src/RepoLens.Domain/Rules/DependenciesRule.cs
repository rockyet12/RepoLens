namespace RepoLens.Domain.Rules;

public sealed class DependenciesRule : IAuditRule
{
    public FindingCategory Category => FindingCategory.Dependencies;

    public RuleOutcome Evaluate(RepoSnapshot snapshot)
    {
        const int max = ScoreWeights.DependenciesMax;
        var points = 0;
        var findings = new List<Finding>();

        var hasLockFile =
            snapshot.HasFileNamed("package-lock.json") ||
            snapshot.HasFileNamed("pnpm-lock.yaml") ||
            snapshot.HasFileNamed("yarn.lock") ||
            snapshot.HasFileNamed("packages.lock.json") ||
            snapshot.HasFileNamed("poetry.lock");
        if (hasLockFile)
            points += 4;
        else
            findings.Add(FindingFactory.Create(
                "deps.no-lockfile",
                Category,
                FindingSeverity.Medium,
                LocalizedText.Of("Sin archivo de lock", "No lock file"),
                LocalizedText.Of(
                    "Las versiones de dependencias no están fijadas por un archivo de lock.",
                    "Dependency versions are not pinned by a lock file."),
                LocalizedText.Of(
                    "Commiteá el archivo de lock para que los builds sean reproducibles.",
                    "Commit the lock file so builds are reproducible.")));

        var hasCentralVersioning =
            snapshot.HasFileNamed("Directory.Packages.props") ||
            snapshot.HasFileNamed("Directory.Build.props") ||
            snapshot.HasFileNamed(".nvmrc") ||
            snapshot.HasFileNamed(".tool-versions");
        if (hasCentralVersioning)
            points += 4;
        else
            findings.Add(FindingFactory.Create(
                "deps.no-central",
                Category,
                FindingSeverity.Low,
                LocalizedText.Of("Toolchain sin fijar", "No pinned toolchain"),
                LocalizedText.Of(
                    "No se encontró un archivo central de versiones de paquetes o runtime.",
                    "No central package or runtime version file was found."),
                LocalizedText.Of(
                    "Fijá el SDK/runtime (.nvmrc, Directory.Packages.props) para que todos usen las mismas versiones.",
                    "Pin the SDK/runtime (.nvmrc, Directory.Packages.props) so everyone uses the same versions.")));

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
