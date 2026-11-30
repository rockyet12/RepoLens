using RepoLens.Domain;

namespace RepoLens.Application;

/// <summary>
/// Optional natural-language enrichment on top of the deterministic audit.
/// Implementations must never throw for business reasons: when unavailable or
/// rate-limited they return <see cref="AiReview.Disabled"/> so the audit still
/// works end to end.
/// </summary>
public interface IAuditNarrator
{
    Task<AiReview> NarrateAsync(RepoAudit audit, CancellationToken cancellationToken = default);
}

public sealed record AiReview(string Summary, IReadOnlyList<string> Priorities, bool Enabled)
{
    public static AiReview Disabled { get; } = new(
        "AI review is not configured. Set the OpenAI API key to enable a written summary.",
        Array.Empty<string>(),
        false);
}
