using RepoLens.Domain;

namespace RepoLens.Tests;

public class AuditEvaluatorTests
{
    [Fact]
    public void Empty_repository_scores_zero()
    {
        var audit = new AuditEvaluator().Evaluate(SnapshotFactory.Empty());

        Assert.Equal(0, audit.Score);
        Assert.Equal("E", audit.Grade);
        Assert.NotEmpty(audit.Findings);
    }

    [Fact]
    public void Well_rounded_repository_scores_a()
    {
        var snapshot = SnapshotFactory.Create(
            "README.md", "LICENSE", "docs/architecture.md", ".env.example",
            ".gitignore", ".editorconfig",
            "RepoLens.sln", "Directory.Packages.props",
            "src/RepoLens.Domain/Order.cs",
            "src/RepoLens.Application/Handler.cs",
            "tests/RepoLens.Tests/OrderTests.cs",
            "tests/RepoLens.Tests/PaymentTests.cs",
            "tests/RepoLens.Tests/RefundTests.cs",
            "tests/RepoLens.Tests/ReceiptTests.cs",
            "tests/RepoLens.Tests/CustomerTests.cs",
            "tests/RepoLens.Tests/MenuTests.cs",
            "tests/RepoLens.Tests/CartTests.cs",
            "tests/RepoLens.Tests/SellerTests.cs",
            "tests/RepoLens.Tests/ReportTests.cs",
            "tests/RepoLens.Tests/A.Tests.csproj",
            ".nycrc",
            ".github/workflows/ci.yml",
            "Dockerfile",
            "docker-compose.yml",
            "package-lock.json");

        var audit = new AuditEvaluator().Evaluate(snapshot);

        Assert.Equal(ScoreWeights.TotalMax, audit.Score);
        Assert.Equal("A", audit.Grade);
        Assert.Empty(audit.Findings);
    }

    [Fact]
    public void Score_never_exceeds_one_hundred_even_with_extra_points()
    {
        var audit = new AuditEvaluator().Evaluate(SnapshotFactory.Create(
            "README.md", "LICENSE", "docs/x.md", ".env.example", ".gitignore", ".editorconfig",
            "Dockerfile", "docker-compose.yml", ".github/workflows/ci.yml", "migrations/a.sql",
            "package-lock.json", "Directory.Packages.props", "src/Domain/a.cs", "RepoLens.sln",
            "tests/A.Tests.csproj", "tests/BTests.cs", ".nycrc"));

        Assert.InRange(audit.Score, 0, ScoreWeights.TotalMax);
    }

    [Fact]
    public void Breakdown_covers_every_category_and_sums_to_the_score()
    {
        var audit = new AuditEvaluator().Evaluate(SnapshotFactory.Create("src/a.cs", "README.md"));

        Assert.Equal(6, audit.Breakdown.Count);
        Assert.Equal(audit.Score, audit.Breakdown.Sum(b => b.EarnedPoints));
    }

    [Fact]
    public void Findings_are_ordered_by_severity_descending()
    {
        var audit = new AuditEvaluator().Evaluate(SnapshotFactory.Create("src/a.cs"));
        var severities = audit.Findings.Select(f => f.Severity).ToList();

        for (var i = 1; i < severities.Count; i++)
            Assert.True(severities[i - 1] >= severities[i]);
    }
}
