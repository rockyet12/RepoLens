import { useMemo, useState } from "react";
import type { Finding, Severity } from "../api/client";
import { useLang } from "../i18n";

const severityColor: Record<Severity, string> = {
  High: "var(--color-critical)",
  Medium: "var(--color-warning)",
  Low: "var(--color-info)",
  Info: "var(--color-muted)",
};

const severityOrder: Severity[] = ["High", "Medium", "Low", "Info"];

type Filter = "All" | Severity;

const categoryEs: Record<Finding["category"], string> = {
  Testing: "Tests",
  Structure: "Estructura",
  Documentation: "Documentación",
  Automation: "Automatización",
  Dependencies: "Dependencias",
  Hygiene: "Higiene",
};

const severityEs: Record<Severity, string> = {
  High: "Alta",
  Medium: "Media",
  Low: "Baja",
  Info: "Info",
};

export function FindingList({ findings }: { findings: Finding[] }) {
  const { t, pick } = useLang();
  const [filter, setFilter] = useState<Filter>("All");
  const [expanded, setExpanded] = useState<string | null>(findings[0]?.id ?? null);

  const counts = useMemo(() => {
    const map = new Map<Severity, number>();
    for (const f of findings) map.set(f.severity, (map.get(f.severity) ?? 0) + 1);
    return map;
  }, [findings]);

  const visible = filter === "All" ? findings : findings.filter((f) => f.severity === filter);

  if (findings.length === 0) {
    return (
      <div className="border border-line bg-panel px-5 py-8 text-center">
        <p className="text-[0.9rem] text-fg">{t("noFindingsTitle")}</p>
        <p className="mt-1 font-mono text-[0.7rem] text-muted">{t("noFindingsSub")}</p>
      </div>
    );
  }

  return (
    <div>
      <div className="flex flex-wrap items-center gap-1.5">
        <FilterChip active={filter === "All"} onClick={() => setFilter("All")}>
          {t("all")} <span className="tabular-nums opacity-60">{findings.length}</span>
        </FilterChip>
        {severityOrder.map((severity) => {
          const count = counts.get(severity) ?? 0;
          if (count === 0) return null;
          return (
            <FilterChip
              key={severity}
              active={filter === severity}
              onClick={() => setFilter(severity)}
              color={severityColor[severity]}
            >
              {pick({ es: severityEs[severity], en: severity })}{" "}
              <span className="tabular-nums opacity-60">{count}</span>
            </FilterChip>
          );
        })}
      </div>

      <ul className="mt-4 border-t border-line">
        {visible.map((finding) => {
          const open = expanded === finding.id;
          return (
            <li key={finding.id} className="border-b border-line">
              <button
                type="button"
                onClick={() => setExpanded((prev) => (prev === finding.id ? null : finding.id))}
                aria-expanded={open}
                className="flex w-full items-start gap-3 py-3.5 text-left"
              >
                <span
                  aria-hidden="true"
                  className="mt-1.5 size-2 shrink-0 rounded-full"
                  style={{ background: severityColor[finding.severity] }}
                />
                <span className="min-w-0 flex-1">
                  <span className="flex flex-wrap items-baseline gap-x-3 gap-y-1">
                    <span className="text-[0.9rem] text-fg">{pick(finding.title)}</span>
                    <span className="font-mono text-[0.58rem] tracking-[0.1em] text-muted uppercase">
                      {pick({ es: categoryEs[finding.category], en: finding.category })}
                    </span>
                  </span>
                  <span className="mt-0.5 block text-[0.8rem] leading-relaxed text-muted">
                    {pick(finding.detail)}
                  </span>
                </span>
                <svg
                  width="12"
                  height="12"
                  viewBox="0 0 24 24"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="2"
                  aria-hidden="true"
                  className={`mt-1.5 shrink-0 text-muted transition-transform duration-300 ${open ? "rotate-45" : ""}`}
                >
                  <path d="M12 5v14M5 12h14" />
                </svg>
              </button>
              <div
                className="grid transition-[grid-template-rows] duration-300 ease-[cubic-bezier(0.16,1,0.3,1)]"
                style={{ gridTemplateRows: open ? "1fr" : "0fr" }}
              >
                <div className="overflow-hidden">
                  <p
                    className="mb-4 ml-5 border-l pl-3 text-[0.8rem] leading-relaxed text-fg/85"
                    style={{ borderColor: severityColor[finding.severity] }}
                  >
                    {pick(finding.recommendation)}
                  </p>
                </div>
              </div>
            </li>
          );
        })}
      </ul>
    </div>
  );
}

function FilterChip({
  active,
  onClick,
  color,
  children,
}: {
  active: boolean;
  onClick: () => void;
  color?: string;
  children: React.ReactNode;
}) {
  return (
    <button
      type="button"
      onClick={onClick}
      aria-pressed={active}
      className={`inline-flex items-center gap-1.5 border px-2.5 py-1 font-mono text-[0.64rem] tracking-[0.04em] transition-colors ${
        active ? "text-fg" : "text-muted hover:text-fg"
      }`}
      style={{
        borderColor: active ? (color ?? "var(--color-signal)") : "var(--color-line)",
        background: active ? "var(--color-panel-2)" : "transparent",
      }}
    >
      {color && !active && (
        <span aria-hidden="true" className="size-1.5 rounded-full" style={{ background: color }} />
      )}
      {children}
    </button>
  );
}
