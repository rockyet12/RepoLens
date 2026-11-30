import { useState } from "react";
import "./index.css";
import { reviewRepository, type AuditResult } from "./api/client";
import { ScoreDial } from "./components/ScoreDial";
import { BreakdownBars } from "./components/BreakdownBars";
import { FindingList } from "./components/FindingList";
import { AiReviewPanel } from "./components/AiReviewPanel";
import { LangProvider, useLang } from "./i18n";

const examples = ["rockyet12/Gunter-Bar", "rockyet12/Burguer-GIU", "vercel/next.js"];

function Shell() {
  const { lang, setLang, t, pick } = useLang();
  const [input, setInput] = useState("");
  const [result, setResult] = useState<AuditResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function run(repository: string) {
    if (!repository.trim() || loading) return;
    setLoading(true);
    setError(null);
    try {
      const data = await reviewRepository(repository.trim());
      setResult(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : t("genericError"));
      setResult(null);
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="flex min-h-screen flex-col">
      <header className="sticky top-0 z-20 border-b border-line bg-canvas/85 backdrop-blur-md">
        <div className="mx-auto flex h-14 w-full max-w-6xl items-center justify-between gap-4 px-5 sm:px-8">
          <div className="flex min-w-0 items-center gap-2.5">
            <span className="grid size-6 shrink-0 place-items-center border border-signal/50 font-mono text-[0.62rem] text-signal">
              RL
            </span>
            <span className="text-[0.92rem] font-medium tracking-tight">RepoLens</span>
            <span className="hidden truncate font-mono text-[0.6rem] tracking-[0.14em] text-muted uppercase sm:inline">
              {t("brand")}
            </span>
          </div>

          <div className="flex shrink-0 items-center gap-3 sm:gap-5">
            <a
              href="https://github.com/rockyet12"
              target="_blank"
              rel="noreferrer"
              className="hidden font-mono text-[0.7rem] text-muted transition-colors hover:text-fg sm:inline"
            >
              rockyet12 ↗
            </a>
            <div
              role="group"
              aria-label={pick({ es: "Idioma", en: "Language" })}
              className="flex items-center border border-line p-0.5"
            >
              {(["es", "en"] as const).map((code) => (
                <button
                  key={code}
                  type="button"
                  onClick={() => setLang(code)}
                  aria-pressed={lang === code}
                  className={`px-2 py-1 font-mono text-[0.6rem] tracking-[0.1em] transition-colors ${
                    lang === code ? "bg-signal/15 text-signal" : "text-muted hover:text-fg"
                  }`}
                >
                  {code.toUpperCase()}
                </button>
              ))}
            </div>
          </div>
        </div>
      </header>

      <main className="mx-auto w-full max-w-6xl flex-1 px-5 pt-12 pb-24 sm:px-8">
        <section className="max-w-2xl">
          <p className="font-mono text-[0.66rem] tracking-[0.2em] text-signal uppercase">
            {t("kicker")}
          </p>
          <h1 className="mt-4 text-[2.1rem] leading-[1.04] font-semibold tracking-tight sm:text-[3rem]">
            {t("headline1")}
            <br />
            <span className="text-muted">{t("headline2")}</span>
          </h1>
          <p className="mt-4 max-w-xl text-[0.92rem] leading-relaxed text-muted">
            {t("intro")}
          </p>

          <form
            className="mt-8 flex flex-col gap-2.5 sm:flex-row"
            onSubmit={(event) => {
              event.preventDefault();
              void run(input);
            }}
          >
            <label htmlFor="repo" className="sr-only">
              {t("inputLabel")}
            </label>
            <div className="relative flex-1">
              <span aria-hidden="true" className="pointer-events-none absolute top-1/2 left-3.5 -translate-y-1/2 font-mono text-[0.8rem] text-muted">
                github.com/
              </span>
              <input
                id="repo"
                value={input}
                onChange={(event) => setInput(event.target.value)}
                placeholder="rockyet12/Gunter-Bar"
                spellCheck={false}
                autoComplete="off"
                className="h-11 w-full border border-line bg-panel pr-3.5 pl-[6.6rem] font-mono text-[0.82rem] text-fg placeholder:text-muted/60 focus:border-signal/60 focus:outline-none"
              />
            </div>
            <button
              type="submit"
              disabled={loading || !input.trim()}
              className="inline-flex h-11 items-center justify-center gap-2 bg-signal px-5 font-mono text-[0.76rem] tracking-[0.04em] text-[#04201e] transition-opacity hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-40"
            >
              {loading ? t("analyzing") : t("run")}
            </button>
          </form>

          <div className="mt-3 flex flex-wrap items-center gap-2">
            <span className="font-mono text-[0.62rem] text-muted/70">{t("try")}</span>
            {examples.map((example) => (
              <button
                key={example}
                type="button"
                onClick={() => {
                  setInput(example);
                  void run(example);
                }}
                className="border border-line px-2 py-1 font-mono text-[0.62rem] text-muted transition-colors hover:border-line-2 hover:text-fg"
              >
                {example}
              </button>
            ))}
          </div>
        </section>

        {error && (
          <div role="alert" className="mt-8 border border-critical/40 bg-critical/5 px-4 py-3">
            <p className="font-mono text-[0.72rem] text-critical">{error}</p>
          </div>
        )}

        {loading && !result && <LoadingState />}

        {result && <AuditDashboard result={result} />}
      </main>

      <footer className="mt-auto border-t border-line">
        <div className="mx-auto flex w-full max-w-6xl flex-col gap-2 px-5 py-6 font-mono text-[0.62rem] text-muted sm:flex-row sm:items-center sm:justify-between sm:px-8">
          <span>{t("footerLeft")}</span>
          <span>{t("footerRight")}</span>
        </div>
      </footer>
    </div>
  );
}

function LoadingState() {
  return (
    <div className="mt-10 grid gap-3 sm:grid-cols-3" aria-live="polite" aria-busy="true">
      {[0, 1, 2].map((i) => (
        <div key={i} className="h-28 animate-pulse border border-line bg-panel" />
      ))}
    </div>
  );
}

function AuditDashboard({ result }: { result: AuditResult }) {
  const { t, pick } = useLang();
  const { summary, breakdown, findings, ai } = result;

  return (
    <section className="mt-12">
      <div className="grid gap-4 lg:grid-cols-12">
        <div className="border border-line bg-panel p-6 lg:col-span-4">
          <p className="font-mono text-[0.6rem] tracking-[0.16em] text-muted uppercase">{t("repository")}</p>
          <h2 className="mt-1.5 truncate text-[1.2rem] font-medium">{summary.repository}</h2>
          <div className="mt-3 flex flex-wrap gap-x-4 gap-y-1 font-mono text-[0.64rem] text-muted">
            <span>{summary.primaryLanguage}</span>
            <span>
              {summary.fileCount} {t("files")}
            </span>
            <span>{summary.defaultBranch}</span>
          </div>

          <div className="mt-6 flex justify-center border-t border-line pt-6">
            <ScoreDial score={summary.score} grade={summary.grade} label={t("scoreLabel")} />
          </div>
        </div>

        <div className="border border-line bg-panel p-6 lg:col-span-4">
          <p className="font-mono text-[0.6rem] tracking-[0.16em] text-muted uppercase">{t("breakdown")}</p>
          <div className="mt-4">
            <BreakdownBars breakdown={breakdown} />
          </div>
        </div>

        <div className="lg:col-span-4">
          <AiReviewPanel ai={ai} />
        </div>
      </div>

      <div className="mt-10">
        <div className="flex items-baseline justify-between gap-4">
          <h3 className="text-[1.05rem] font-medium">{t("findings")}</h3>
          <p className="font-mono text-[0.64rem] text-muted">
            {findings.length} {pick({ es: "en total", en: "total" })}
          </p>
        </div>
        <div className="mt-4">
          <FindingList findings={findings} />
        </div>
      </div>
    </section>
  );
}

export default function App() {
  return (
    <LangProvider>
      <Shell />
    </LangProvider>
  );
}
