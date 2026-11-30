import type { AiReview } from "../api/client";

export function AiReviewPanel({ ai }: { ai: AiReview }) {
  return (
    <div className="flex h-full flex-col border border-line bg-panel p-6">
      <div className="flex items-center justify-between gap-3">
        <p className="font-mono text-[0.6rem] tracking-[0.16em] text-muted uppercase">AI review</p>
        <span
          className={`border px-1.5 py-0.5 font-mono text-[0.52rem] tracking-[0.1em] uppercase ${
            ai.enabled
              ? "border-signal/40 text-signal"
              : "border-line-2 text-muted"
          }`}
        >
          {ai.enabled ? "enabled" : "off"}
        </span>
      </div>

      {ai.enabled ? (
        <>
          <p className="mt-3 text-[0.86rem] leading-relaxed text-fg/90">{ai.summary}</p>
          {ai.priorities.length > 0 && (
            <>
              <p className="mt-5 font-mono text-[0.58rem] tracking-[0.12em] text-muted uppercase">
                Priorities
              </p>
              <ol className="mt-2 space-y-1.5">
                {ai.priorities.map((priority, index) => (
                  <li key={priority} className="flex gap-2 text-[0.8rem] leading-relaxed text-muted">
                    <span className="font-mono text-[0.66rem] text-signal">{index + 1}.</span>
                    <span>{priority}</span>
                  </li>
                ))}
              </ol>
            </>
          )}
        </>
      ) : (
        <>
          <p className="mt-3 text-[0.84rem] leading-relaxed text-muted">{ai.summary}</p>
          <div className="mt-4 border border-line bg-panel-2 p-3">
            <p className="font-mono text-[0.6rem] leading-relaxed text-muted/80">
              The deterministic audit above runs fully offline. Enable the AI summary by setting
              <span className="text-fg/80"> OpenAi__ApiKey</span> on the API.
            </p>
          </div>
        </>
      )}

      <p className="mt-auto pt-5 font-mono text-[0.58rem] text-muted/60">
        Narration never changes the score.
      </p>
    </div>
  );
}
