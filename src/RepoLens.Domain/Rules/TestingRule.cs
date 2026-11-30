namespace RepoLens.Domain.Rules;

public sealed class TestingRule : IAuditRule
{
    public FindingCategory Category => FindingCategory.Testing;

    public RuleOutcome Evaluate(RepoSnapshot snapshot)
    {
        const int max = ScoreWeights.TestingMax;
        var points = 0;
        var findings = new List<Finding>();

        var hasTestProject =
            snapshot.HasFileEndingWith(".Tests.csproj") ||
            snapshot.HasFileEndingWith(".Test.csproj") ||
            snapshot.HasDirectory("tests") ||
            snapshot.HasDirectory("test") ||
            snapshot.HasDirectory("__tests__");
        if (hasTestProject)
            points += 10;
        else
            findings.Add(FindingFactory.Create(
                "testing.none",
                Category,
                FindingSeverity.High,
                LocalizedText.Of("Sin proyecto de tests", "No test project"),
                LocalizedText.Of(
                    "No se encontró una carpeta tests, test ni __tests__.",
                    "No tests, tests/ or __tests__ folder was found."),
                LocalizedText.Of(
                    "Agregá un proyecto de tests. Aunque sean pocos tests sobre la lógica central, la confianza sube mucho.",
                    "Add a test project. Even a handful of tests on core logic raises confidence a lot.")));

        var testFileCount =
            snapshot.CountFilesEndingWith("Tests.cs") +
            snapshot.CountFilesEndingWith(".test.ts") +
            snapshot.CountFilesEndingWith(".test.tsx") +
            snapshot.CountFilesEndingWith(".spec.ts") +
            snapshot.CountFilesEndingWith("_test.py") +
            snapshot.CountFilesEndingWith("Test.php");

        if (testFileCount >= 8)
            points += 10;
        else if (testFileCount > 0)
            points += 5;
        else
            findings.Add(FindingFactory.Create(
                "testing.thin",
                Category,
                FindingSeverity.Medium,
                LocalizedText.Of("Sin archivos de test", "No test files"),
                LocalizedText.Of(
                    "Existe una carpeta de tests pero no se detectaron archivos de test individuales.",
                    "A test folder exists but no individual test files were detected."),
                LocalizedText.Of(
                    "Agregá archivos de test reales (por ejemplo *.Tests.cs o *.test.ts) que cubran los flujos principales.",
                    "Add real test files (e.g. *.Tests.cs or *.test.ts) covering the main flows.")));

        var hasCoverageConfig =
            snapshot.HasFileNamed(".coverlet") ||
            snapshot.HasFileNamed("coverage.config.js") ||
            snapshot.HasFileNamed(".nycrc") ||
            snapshot.HasFileNamed(".nycrc.json") ||
            snapshot.HasFileNamed("codecov.yml");
        if (hasCoverageConfig)
            points += 5;
        else
            findings.Add(FindingFactory.Create(
                "testing.coverage",
                Category,
                FindingSeverity.Low,
                LocalizedText.Of("Sin configuración de cobertura", "No coverage configuration"),
                LocalizedText.Of(
                    "La herramienta de cobertura no está configurada.",
                    "Coverage tooling is not configured."),
                LocalizedText.Of(
                    "Activá la medición de cobertura y publicá el reporte para que el progreso sea visible.",
                    "Turn on coverage collection and publish the report so progress is visible.")));

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
