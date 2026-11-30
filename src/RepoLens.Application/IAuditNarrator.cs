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

public sealed record AiReview(LocalizedDto Summary, LocalizedListDto Priorities, bool Enabled)
{
    public static AiReview Disabled { get; } = new(
        new LocalizedDto(
            "La revisión con IA no está configurada. Definí la API key de OpenAI para habilitar el resumen escrito.",
            "AI review is not configured. Set the OpenAI API key to enable a written summary."),
        new LocalizedListDto(Array.Empty<string>(), Array.Empty<string>()),
        false);
}
