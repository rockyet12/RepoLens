namespace RepoLens.Domain;

using RepoLens.Domain.Rules;

/// <summary>
/// Runs every rule against a snapshot and composes the final audit. This is the
/// deterministic core: same snapshot in, same audit out, no network calls.
/// </summary>
public sealed class AuditEvaluator
{
    private readonly IReadOnlyList<IAuditRule> _rules;

    public static IReadOnlyList<IAuditRule> DefaultRules { get; } = new IAuditRule[]
    {
        new StructureRule(),
        new TestingRule(),
        new DocumentationRule(),
        new AutomationRule(),
        new DependenciesRule(),
        new HygieneRule(),
    };

    public AuditEvaluator(IReadOnlyList<IAuditRule>? rules = null)
    {
        _rules = rules ?? DefaultRules;
    }

    public RepoAudit Evaluate(RepoSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var outcomes = _rules.Select(rule => rule.Evaluate(snapshot)).ToList();

        var earned = outcomes.Sum(o => o.EarnedPoints);
        var score = Math.Clamp(earned, 0, ScoreWeights.TotalMax);

        var breakdown = outcomes
            .GroupBy(o => o.Category)
            .Select(g => new ScoreBreakdown(g.Key, ScoreWeights.MaxFor(g.Key), g.Sum(x => x.EarnedPoints)))
            .OrderByDescending(b => b.MaxPoints)
            .ToList();

        var findings = outcomes
            .SelectMany(o => o.Findings)
            .OrderByDescending(f => f.Severity)
            .ThenBy(f => f.Id, StringComparer.Ordinal)
            .ToList();

        return new RepoAudit(snapshot, score, breakdown, findings);
    }
}
