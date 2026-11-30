namespace RepoLens.Domain;

public sealed record RuleOutcome(
    FindingCategory Category,
    int EarnedPoints,
    IReadOnlyList<Finding> Findings);

/// <summary>
/// A single audit rule. Each rule inspects a snapshot and awards points within
/// its category plus zero or more findings. Rules never sum scores themselves —
/// the <see cref="AuditEvaluator"/> does that.
/// </summary>
public interface IAuditRule
{
    FindingCategory Category { get; }
    RuleOutcome Evaluate(RepoSnapshot snapshot);
}
