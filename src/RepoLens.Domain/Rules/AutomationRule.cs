namespace RepoLens.Domain.Rules;

public sealed class AutomationRule : IAuditRule
{
    public FindingCategory Category => FindingCategory.Automation;

    public RuleOutcome Evaluate(RepoSnapshot snapshot)
    {
        const int max = ScoreWeights.AutomationMax;
        var points = 0;
        var findings = new List<Finding>();

        var hasCi =
            snapshot.HasDirectory(".github/workflows") ||
            snapshot.HasFileNamed(".gitlab-ci.yml") ||
            snapshot.HasFileNamed("azure-pipelines.yml") ||
            snapshot.HasFileNamed(".circleci/config.yml");
        if (hasCi)
            points += 8;
        else
            findings.Add(new Finding(
                "automation.no-ci",
                Category,
                FindingSeverity.High,
                "No continuous integration",
                "No CI workflow was found.",
                "Add a GitHub Actions workflow that builds and runs tests on every push."));

        var hasContainers = snapshot.HasFileNamed("Dockerfile") || snapshot.HasFileNamed("docker-compose.yml");
        if (hasContainers)
            points += 6;
        else
            findings.Add(new Finding(
                "automation.no-container",
                Category,
                FindingSeverity.Medium,
                "No container setup",
                "There is no Dockerfile or docker-compose file.",
                "Add a Dockerfile so the project runs the same everywhere with one command."));

        var hasMigrations =
            snapshot.HasDirectory("migrations") ||
            snapshot.HasDirectory("src/RepoLens.Infrastructure/Migrations") ||
            snapshot.HasDirectory("prisma/migrations");
        var hasDbSetup = snapshot.HasFileNamed("docker-compose.yml") || snapshot.HasFileNamed("appsettings.json");
        if (hasMigrations || hasDbSetup)
            points += 6;
        else
            findings.Add(new Finding(
                "automation.no-db",
                Category,
                FindingSeverity.Low,
                "No reproducible environment",
                "No migrations or environment configuration were detected.",
                "Commit migrations and a compose file so the database can be recreated from scratch."));

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
