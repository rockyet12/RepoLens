using RepoLens.Domain;
using RepoLens.Domain.Rules;

namespace RepoLens.Tests;

public class RuleTests
{
    [Fact]
    public void StructureRule_awards_full_points_for_a_clean_layout()
    {
        var snapshot = SnapshotFactory.Create(
            "README.md",
            "RepoLens.sln",
            "src/RepoLens.Domain/Entity.cs",
            "package.json");

        var outcome = new StructureRule().Evaluate(snapshot);

        Assert.Equal(ScoreWeights.StructureMax, outcome.EarnedPoints);
        Assert.Empty(outcome.Findings);
    }

    [Fact]
    public void StructureRule_flags_a_flat_root_with_many_files()
    {
        var paths = Enumerable.Range(0, 25).Select(i => $"File{i}.cs").ToArray();
        var snapshot = SnapshotFactory.Create(paths);

        var outcome = new StructureRule().Evaluate(snapshot);

        Assert.Contains(outcome.Findings, f => f.Id == "structure.flat-root");
        Assert.Contains(outcome.Findings, f => f.Id == "structure.no-src");
    }

    [Fact]
    public void TestingRule_rewards_test_files_and_coverage_config()
    {
        var snapshot = SnapshotFactory.Create(
            "tests/A.Tests.csproj",
            "tests/OrderTests.cs",
            "tests/PaymentTests.cs",
            "tests/RefundTests.cs",
            "tests/ReceiptTests.cs",
            "tests/CustomerTests.cs",
            "tests/MenuTests.cs",
            "tests/CartTests.cs",
            "tests/SellerTests.cs",
            "tests/ReportTests.cs",
            ".nycrc");

        var outcome = new TestingRule().Evaluate(snapshot);

        Assert.Equal(ScoreWeights.TestingMax, outcome.EarnedPoints);
    }

    [Fact]
    public void TestingRule_marks_missing_tests_as_high_severity()
    {
        var snapshot = SnapshotFactory.Create("src/Program.cs");

        var outcome = new TestingRule().Evaluate(snapshot);

        var finding = Assert.Single(outcome.Findings, f => f.Id == "testing.none");
        Assert.Equal(FindingSeverity.High, finding.Severity);
    }

    [Fact]
    public void DocumentationRule_scores_a_complete_docs_set()
    {
        var snapshot = SnapshotFactory.Create(
            "README.md",
            "LICENSE",
            "docs/architecture.md",
            ".env.example");

        var outcome = new DocumentationRule().Evaluate(snapshot);

        Assert.Equal(ScoreWeights.DocumentationMax, outcome.EarnedPoints);
        Assert.Empty(outcome.Findings);
    }

    [Fact]
    public void AutomationRule_requires_ci_and_containers_for_full_points()
    {
        var complete = SnapshotFactory.Create(
            ".github/workflows/ci.yml",
            "Dockerfile",
            "docker-compose.yml");
        var bare = SnapshotFactory.Create("src/Program.cs");

        Assert.Equal(ScoreWeights.AutomationMax, new AutomationRule().Evaluate(complete).EarnedPoints);
        Assert.True(new AutomationRule().Evaluate(bare).EarnedPoints < ScoreWeights.AutomationMax);
    }

    [Fact]
    public void HygieneRule_penalises_tracked_build_artifacts()
    {
        var snapshot = SnapshotFactory.Create(
            ".gitignore",
            ".editorconfig",
            "node_modules/left-pad/index.js");

        var outcome = new HygieneRule().Evaluate(snapshot);

        Assert.Contains(outcome.Findings, f => f.Id == "hygiene.build-artifacts");
        Assert.True(outcome.EarnedPoints < ScoreWeights.HygieneMax);
    }

    [Fact]
    public void HygieneRule_detects_build_artifacts_at_the_repository_root()
    {
        var snapshot = SnapshotFactory.Create(
            ".gitignore",
            ".editorconfig",
            "bin/Debug/app.dll",
            "obj/project.assets.json");

        var outcome = new HygieneRule().Evaluate(snapshot);

        Assert.Contains(outcome.Findings, f => f.Id == "hygiene.build-artifacts");
        Assert.True(outcome.EarnedPoints < ScoreWeights.HygieneMax);
    }

    [Fact]
    public void No_rule_ever_exceeds_its_category_maximum()
    {
        var everything = SnapshotFactory.Create(
            ".gitignore", ".editorconfig", "README.md", "LICENSE", "docs/x.md", ".env.example",
            "Dockerfile", "docker-compose.yml", ".github/workflows/ci.yml", "migrations/init.sql",
            "package-lock.json", "Directory.Packages.props", "src/Domain/a.cs", "RepoLens.sln",
            "tests/A.Tests.csproj", "tests/BTests.cs", ".nycrc");

        foreach (var rule in AuditEvaluator.DefaultRules)
        {
            var outcome = rule.Evaluate(everything);
            Assert.InRange(outcome.EarnedPoints, 0, ScoreWeights.MaxFor(rule.Category));
        }
    }

    [Fact]
    public void Every_finding_text_is_present_in_both_languages()
    {
        var bare = SnapshotFactory.Create("src/a.cs");
        var everything = SnapshotFactory.Create("src/a.cs", "README.md");

        var findings = AuditEvaluator.DefaultRules
            .SelectMany(rule => rule.Evaluate(bare).Findings)
            .Concat(AuditEvaluator.DefaultRules.SelectMany(rule => rule.Evaluate(everything).Findings))
            .ToList();

        Assert.NotEmpty(findings);
        foreach (var finding in findings)
        {
            Assert.False(string.IsNullOrWhiteSpace(finding.Title.Es), $"{finding.Id} title.es");
            Assert.False(string.IsNullOrWhiteSpace(finding.Title.En), $"{finding.Id} title.en");
            Assert.False(string.IsNullOrWhiteSpace(finding.Detail.Es), $"{finding.Id} detail.es");
            Assert.False(string.IsNullOrWhiteSpace(finding.Detail.En), $"{finding.Id} detail.en");
            Assert.False(string.IsNullOrWhiteSpace(finding.Recommendation.Es), $"{finding.Id} rec.es");
            Assert.False(string.IsNullOrWhiteSpace(finding.Recommendation.En), $"{finding.Id} rec.en");
        }
    }
}
