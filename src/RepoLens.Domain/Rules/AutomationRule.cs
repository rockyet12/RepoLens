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
            findings.Add(FindingFactory.Create(
                "automation.no-ci",
                Category,
                FindingSeverity.High,
                LocalizedText.Of("Sin integración continua", "No continuous integration"),
                LocalizedText.Of(
                    "No se encontró ningún workflow de CI.",
                    "No CI workflow was found."),
                LocalizedText.Of(
                    "Agregá un workflow de GitHub Actions que compile y corra los tests en cada push.",
                    "Add a GitHub Actions workflow that builds and runs tests on every push.")));

        var hasContainers = snapshot.HasFileNamed("Dockerfile") || snapshot.HasFileNamed("docker-compose.yml");
        if (hasContainers)
            points += 6;
        else
            findings.Add(FindingFactory.Create(
                "automation.no-container",
                Category,
                FindingSeverity.Medium,
                LocalizedText.Of("Sin contenedores", "No container setup"),
                LocalizedText.Of(
                    "No hay Dockerfile ni archivo de docker-compose.",
                    "There is no Dockerfile or docker-compose file."),
                LocalizedText.Of(
                    "Agregá un Dockerfile para que el proyecto corra igual en cualquier lado con un comando.",
                    "Add a Dockerfile so the project runs the same everywhere with one command.")));

        var hasMigrations =
            snapshot.HasDirectory("migrations") ||
            snapshot.HasDirectory("src/RepoLens.Infrastructure/Migrations") ||
            snapshot.HasDirectory("prisma/migrations");
        var hasDbSetup = snapshot.HasFileNamed("docker-compose.yml") || snapshot.HasFileNamed("appsettings.json");
        if (hasMigrations || hasDbSetup)
            points += 6;
        else
            findings.Add(FindingFactory.Create(
                "automation.no-db",
                Category,
                FindingSeverity.Low,
                LocalizedText.Of("Entorno no reproducible", "No reproducible environment"),
                LocalizedText.Of(
                    "No se detectaron migraciones ni configuración de entorno.",
                    "No migrations or environment configuration were detected."),
                LocalizedText.Of(
                    "Commiteá las migraciones y un archivo de compose para que la base se pueda recrear desde cero.",
                    "Commit migrations and a compose file so the database can be recreated from scratch.")));

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
