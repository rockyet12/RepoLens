import { useEffect, useState } from "react";

function scoreColor(score: number): string {
  if (score >= 85) return "var(--color-good)";
  if (score >= 70) return "var(--color-signal)";
  if (score >= 55) return "var(--color-warning)";
  return "var(--color-critical)";
}

type Props = {
  score: number;
  grade: string;
  label: string;
};

export function ScoreDial({ score, grade, label }: Props) {
  const [shown, setShown] = useState(0);
  const radius = 78;
  const arcLength = Math.PI * radius;
  const color = scoreColor(score);

  useEffect(() => {
    if (window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
      setShown(score);
      return;
    }
    const duration = 1000;
    const start = performance.now();
    let raf = 0;
    const tick = (now: number) => {
      const t = Math.min(1, (now - start) / duration);
      const eased = 1 - Math.pow(1 - t, 3);
      setShown(Math.round(score * eased));
      if (t < 1) raf = requestAnimationFrame(tick);
    };
    raf = requestAnimationFrame(tick);
    return () => cancelAnimationFrame(raf);
  }, [score]);

  const offset = arcLength * (1 - shown / 100);

  return (
    <div className="relative flex flex-col items-center">
      <svg viewBox="0 0 200 116" className="w-full max-w-[260px]" role="img" aria-label={`Puntaje ${score} sobre 100, grado ${grade}`}>
        <path
          d="M 22 100 A 78 78 0 0 1 178 100"
          fill="none"
          stroke="var(--color-line-2)"
          strokeWidth="10"
          strokeLinecap="round"
        />
        <path
          d="M 22 100 A 78 78 0 0 1 178 100"
          fill="none"
          stroke={color}
          strokeWidth="10"
          strokeLinecap="round"
          strokeDasharray={arcLength}
          strokeDashoffset={offset}
        />
      </svg>
      <div className="-mt-14 flex flex-col items-center">
        <span className="font-mono text-[3.2rem] leading-none font-semibold tabular-nums" style={{ color }}>
          {shown}
        </span>
        <span className="mt-1 font-mono text-[0.6rem] tracking-[0.22em] text-muted uppercase">
          {label}
        </span>
        <span
          className="mt-2 grid size-8 place-items-center border font-mono text-[0.8rem]"
          style={{ borderColor: color, color }}
          aria-hidden="true"
        >
          {grade}
        </span>
      </div>
    </div>
  );
}
