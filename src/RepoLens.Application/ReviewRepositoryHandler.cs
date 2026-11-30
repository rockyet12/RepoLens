using RepoLens.Domain;

namespace RepoLens.Application;

/// <summary>
/// The primary use case: parse a user-supplied repo reference, fetch its tree,
/// run the deterministic audit, then optionally ask the narrator for a written
/// summary. Narration failures never fail the request.
/// </summary>
public sealed class ReviewRepositoryHandler
{
    private readonly IRepoProvider _provider;
    private readonly AuditEvaluator _evaluator;
    private readonly IAuditNarrator _narrator;

    public ReviewRepositoryHandler(
        IRepoProvider provider,
        AuditEvaluator evaluator,
        IAuditNarrator narrator)
    {
        _provider = provider;
        _evaluator = evaluator;
        _narrator = narrator;
    }

    public async Task<AuditResultDto> HandleAsync(string repositoryInput, CancellationToken cancellationToken = default)
    {
        if (!RepoRefParser.TryParse(repositoryInput, out var reference))
            throw new InvalidRepoReferenceException(repositoryInput);

        var snapshot = await _provider.GetSnapshotAsync(reference, cancellationToken);
        var audit = _evaluator.Evaluate(snapshot);

        AiReview ai;
        try
        {
            ai = await _narrator.NarrateAsync(audit, cancellationToken);
        }
        catch (Exception)
        {
            ai = AiReview.Disabled;
        }

        return ToDto(audit, ai);
    }

    private static AuditResultDto ToDto(RepoAudit audit, AiReview ai) => new(
        new AuditSummaryDto(
            audit.Snapshot.Reference.ToString(),
            audit.Snapshot.DefaultBranch,
            LanguageDetector.PrimaryLanguage(audit.Snapshot).ToString(),
            audit.Snapshot.FileCount,
            audit.Score,
            audit.Grade),
        audit.Breakdown
            .Select(b => new ScoreBreakdownDto(b.Category.ToString(), b.EarnedPoints, b.MaxPoints))
            .ToList(),
        audit.Findings
            .Select(f => new FindingDto(
                f.Id,
                f.Category.ToString(),
                f.Severity.ToString(),
                new LocalizedDto(f.Title.Es, f.Title.En),
                new LocalizedDto(f.Detail.Es, f.Detail.En),
                new LocalizedDto(f.Recommendation.Es, f.Recommendation.En)))
            .ToList(),
        new AiReviewDto(ai.Summary, ai.Priorities, ai.Enabled));
}

public sealed class InvalidRepoReferenceException : Exception
{
    public InvalidRepoReferenceException(string input)
        : base($"'{input}' is not a valid GitHub repository reference.") { }
}
