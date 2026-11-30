namespace RepoLens.Application;

public sealed record LocalizedDto(string Es, string En);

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
    LocalizedDto Title,
    LocalizedDto Detail,
    LocalizedDto Recommendation);

public sealed record AiReviewDto(
    LocalizedDto Summary,
    LocalizedListDto Priorities,
    bool Enabled);

public sealed record LocalizedListDto(IReadOnlyList<string> Es, IReadOnlyList<string> En);

public sealed record AuditResultDto(
    AuditSummaryDto Summary,
    IReadOnlyList<ScoreBreakdownDto> Breakdown,
    IReadOnlyList<FindingDto> Findings,
    AiReviewDto Ai);
