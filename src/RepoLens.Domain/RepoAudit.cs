namespace RepoLens.Domain;

public sealed record Finding(
    string Id,
    FindingCategory Category,
    FindingSeverity Severity,
    LocalizedText Title,
    LocalizedText Detail,
    LocalizedText Recommendation);

public sealed record ScoreBreakdown(
    FindingCategory Category,
    int MaxPoints,
    int EarnedPoints);

/// <summary>
/// The result of auditing a repository: a 0-100 score, a letter grade, the
/// per-category breakdown that produced it, and the concrete findings.
/// </summary>
public sealed class RepoAudit
{
    public RepoAudit(
        RepoSnapshot snapshot,
        int score,
        IReadOnlyList<ScoreBreakdown> breakdown,
        IReadOnlyList<Finding> findings)
    {
        if (score is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(score), "Score must be between 0 and 100.");

        Snapshot = snapshot;
        Score = score;
        Breakdown = breakdown;
        Findings = findings;
        Grade = GradeFor(score);
    }

    public RepoSnapshot Snapshot { get; }
    public int Score { get; }
    public string Grade { get; }
    public IReadOnlyList<ScoreBreakdown> Breakdown { get; }
    public IReadOnlyList<Finding> Findings { get; }

    public static string GradeFor(int score) => score switch
    {
        >= 90 => "A",
        >= 80 => "B",
        >= 70 => "C",
        >= 55 => "D",
        _ => "E",
    };
}
