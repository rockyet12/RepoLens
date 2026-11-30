using RepoLens.Application;
using RepoLens.Domain;

namespace RepoLens.Infrastructure;

/// <summary>
/// Serves a fixed, realistic repository tree without any network calls. Used for
/// demos, offline development and as a fallback when GitHub is unreachable, so
/// the product is always showable.
/// </summary>
public sealed class DemoRepoProvider : IRepoProvider
{
    private static readonly string[] Files =
    {
        "README.md", "LICENSE", "CHANGELOG.md", ".env.example", ".gitignore", ".editorconfig",
        "RepoLens.sln", "Directory.Packages.props", "global.json", "package.json", "package-lock.json",
        ".github/workflows/ci.yml", "Dockerfile", "docker-compose.yml", ".nycrc",
        "docs/architecture.md", "docs/decisions/0001-clean-architecture.md",
        "src/RepoLens.Domain/RepoSnapshot.cs", "src/RepoLens.Domain/RepoAudit.cs",
        "src/RepoLens.Domain/AuditEvaluator.cs", "src/RepoLens.Domain/Rules/StructureRule.cs",
        "src/RepoLens.Domain/Rules/TestingRule.cs", "src/RepoLens.Domain/Rules/DocumentationRule.cs",
        "src/RepoLens.Application/ReviewRepositoryHandler.cs", "src/RepoLens.Application/RepoRefParser.cs",
        "src/RepoLens.Infrastructure/GitHubRepoProvider.cs", "src/RepoLens.Api/Program.cs",
        "web/src/App.tsx", "web/src/components/ScoreDial.tsx", "web/src/components/FindingList.tsx",
        "web/src/api/client.ts", "web/tsconfig.json",
        "tests/RepoLens.Tests/AuditEvaluatorTests.cs", "tests/RepoLens.Tests/RuleTests.cs",
        "tests/RepoLens.Tests/RepoRefParserTests.cs", "tests/RepoLens.Tests/LanguageDetectorTests.cs",
        "tests/RepoLens.Tests/ReviewRepositoryHandlerTests.cs", "tests/RepoLens.Tests/A.Tests.csproj",
        "tests/RepoLens.Tests/B.Tests.csproj", "tests/RepoLens.Tests/C.Tests.csproj",
        "tests/RepoLens.Tests/D.Tests.csproj",
    };

    public Task<RepoSnapshot> GetSnapshotAsync(RepoRef reference, CancellationToken cancellationToken = default)
    {
        var snapshot = new RepoSnapshot(
            reference,
            "main",
            42,
            RepoVisibility.Public,
            Files.Select(path => new RepoFile(path, 1024)).ToList());

        return Task.FromResult(snapshot);
    }
}
