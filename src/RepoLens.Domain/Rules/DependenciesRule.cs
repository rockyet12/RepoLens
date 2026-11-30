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
            findings.Add(new Finding(
                "deps.no-lockfile",
                Category,
                FindingSeverity.Medium,
                "No lock file",
                "Dependency versions are not pinned by a lock file.",
                "Commit the lock file so builds are reproducible."));

        var hasCentralVersioning =
            snapshot.HasFileNamed("Directory.Packages.props") ||
            snapshot.HasFileNamed("Directory.Build.props") ||
            snapshot.HasFileNamed(".nvmrc") ||
            snapshot.HasFileNamed(".tool-versions");
        if (hasCentralVersioning)
            points += 4;
        else
            findings.Add(new Finding(
                "deps.no-central",
                Category,
                FindingSeverity.Low,
                "No pinned toolchain",
                "No central package or runtime version file was found.",
                "Pin the SDK/runtime (.nvmrc, Directory.Packages.props) so everyone uses the same versions."));

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
