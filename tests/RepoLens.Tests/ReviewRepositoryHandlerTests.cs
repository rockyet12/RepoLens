using RepoLens.Application;
using RepoLens.Domain;

namespace RepoLens.Tests;

public class ReviewRepositoryHandlerTests
{
    private sealed class FakeProvider : IRepoProvider
    {
        private readonly RepoSnapshot _snapshot;
        public FakeProvider(RepoSnapshot snapshot) => _snapshot = snapshot;
        public Task<RepoSnapshot> GetSnapshotAsync(RepoRef reference, CancellationToken cancellationToken = default)
            => Task.FromResult(_snapshot);
    }

    private sealed class FailingNarrator : IAuditNarrator
    {
        public Task<AiReview> NarrateAsync(RepoAudit audit, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("boom");
    }

    private sealed class StubNarrator : IAuditNarrator
    {
        private readonly AiReview _review;
        public StubNarrator(AiReview review) => _review = review;
        public Task<AiReview> NarrateAsync(RepoAudit audit, CancellationToken cancellationToken = default)
            => Task.FromResult(_review);
    }

    [Fact]
    public async Task Rejects_an_invalid_reference_before_calling_the_provider()
    {
        var handler = new ReviewRepositoryHandler(
            new FakeProvider(SnapshotFactory.Empty()),
            new AuditEvaluator(),
            new StubNarrator(AiReview.Disabled));

        await Assert.ThrowsAsync<InvalidRepoReferenceException>(
            () => handler.HandleAsync("definitely not a repo"));
    }

    [Fact]
    public async Task Returns_the_deterministic_audit_when_narration_fails()
    {
        var handler = new ReviewRepositoryHandler(
            new FakeProvider(SnapshotFactory.Create("README.md", "src/a.cs")),
            new AuditEvaluator(),
            new FailingNarrator());

        var result = await handler.HandleAsync("rockyet12/sample");

        Assert.False(result.Ai.Enabled);
        Assert.True(result.Summary.Score > 0);
        Assert.Equal("sample", result.Summary.Repository.Split('/')[1]);
    }

    [Fact]
    public async Task Includes_the_ai_review_when_the_narrator_succeeds()
    {
        var review = new AiReview("Looks solid.", new[] { "Add tests", "Add CI" }, true);
        var handler = new ReviewRepositoryHandler(
            new FakeProvider(SnapshotFactory.Create("README.md")),
            new AuditEvaluator(),
            new StubNarrator(review));

        var result = await handler.HandleAsync("rockyet12/sample");

        Assert.True(result.Ai.Enabled);
        Assert.Equal("Looks solid.", result.Ai.Summary);
        Assert.Equal(2, result.Ai.Priorities.Count);
    }

    [Fact]
    public async Task Maps_every_finding_into_the_dto()
    {
        var handler = new ReviewRepositoryHandler(
            new FakeProvider(SnapshotFactory.Create("src/a.cs")),
            new AuditEvaluator(),
            new StubNarrator(AiReview.Disabled));

        var result = await handler.HandleAsync("rockyet12/sample");

        Assert.NotEmpty(result.Findings);
        Assert.All(result.Findings, f =>
        {
            Assert.False(string.IsNullOrWhiteSpace(f.Title));
            Assert.False(string.IsNullOrWhiteSpace(f.Recommendation));
        });
    }
}
