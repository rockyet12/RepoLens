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
            findings.Add(new Finding(
                "testing.none",
                Category,
                FindingSeverity.High,
                "No test project",
                "No tests, tests/ or __tests__ folder was found.",
                "Add a test project. Even a handful of tests on core logic raises confidence a lot."));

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
            findings.Add(new Finding(
                "testing.thin",
                Category,
                FindingSeverity.Medium,
                "No test files",
                "A test folder exists but no individual test files were detected.",
                "Add real test files (e.g. *.Tests.cs or *.test.ts) covering the main flows."));

        var hasCoverageConfig =
            snapshot.HasFileNamed(".coverlet") ||
            snapshot.HasFileNamed("coverage.config.js") ||
            snapshot.HasFileNamed(".nycrc") ||
            snapshot.HasFileNamed(".nycrc.json") ||
            snapshot.HasFileNamed("codecov.yml");
        if (hasCoverageConfig)
            points += 5;
        else
            findings.Add(new Finding(
                "testing.coverage",
                Category,
                FindingSeverity.Low,
                "No coverage configuration",
                "Coverage tooling is not configured.",
                "Turn on coverage collection and publish the report so progress is visible."));

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
