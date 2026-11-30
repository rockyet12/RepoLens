namespace RepoLens.Application;

public sealed record AuditSummaryDto(
    string Repository,
    string DefaultBranch,
    string PrimaryLanguage,
    int FileCount,
    int Score,
    string Grade);

public sealed record ScoreBreakdownDto(
    string Category,
    int Earned,
    int Max);

public sealed record FindingDto(
    string Id,
    string Category,
    string Severity,
    string Title,
    string Detail,
    string Recommendation);

public sealed record AiReviewDto(
    string Summary,
    IReadOnlyList<string> Priorities,
    bool Enabled);

public sealed record AuditResultDto(
    AuditSummaryDto Summary,
    IReadOnlyList<ScoreBreakdownDto> Breakdown,
    IReadOnlyList<FindingDto> Findings,
    AiReviewDto Ai);
