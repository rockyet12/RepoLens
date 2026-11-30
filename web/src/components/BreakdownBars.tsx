import type { ScoreBreakdown } from "../api/client";
import { useLang } from "../i18n";

export function BreakdownBars({ breakdown }: { breakdown: ScoreBreakdown[] }) {
  const { pick } = useLang();

  return (
    <ul className="space-y-2.5">
      {breakdown.map((row) => {
        const pct = row.max === 0 ? 0 : Math.round((row.earned / row.max) * 100);
        const healthy = pct >= 80;
        const weak = pct < 50;
        return (
          <li key={row.category}>
            <div className="flex items-baseline justify-between gap-3">
              <span className="text-[0.82rem] text-fg">
                {pick({ es: categoryEs[row.category], en: row.category })}
              </span>
              <span className="font-mono text-[0.68rem] tabular-nums text-muted">
                {row.earned}
                <span className="text-muted/50">/{row.max}</span>
              </span>
            </div>
            <div className="mt-1.5 h-1.5 w-full overflow-hidden bg-line">
              <div
                className="h-full origin-left"
                style={{
                  width: `${pct}%`,
                  background: healthy ? "var(--color-good)" : weak ? "var(--color-critical)" : "var(--color-warning)",
                  transition: "width 0.7s cubic-bezier(0.16,1,0.3,1)",
                }}
              />
            </div>
          </li>
        );
      })}
    </ul>
  );
}

const categoryEs: Record<ScoreBreakdown["category"], string> = {
  Testing: "Tests",
  Structure: "Estructura",
  Documentation: "Documentación",
  Automation: "Automatización",
  Dependencies: "Dependencias",
  Hygiene: "Higiene",
};
