import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";

export type Lang = "es" | "en";
export type L = { es: string; en: string };
export type LList = { es: string[]; en: string[] };

const STORAGE_KEY = "repolens-lang";

const dict = {
  brand: { es: "/ auditoría de repos", en: "/ repo audit" },
  kicker: {
    es: "Revisión determinística · resumen con IA opcional",
    en: "Deterministic review · optional AI summary",
  },
  headline1: { es: "Pegá un repo de GitHub.", en: "Paste a GitHub repo." },
  headline2: {
    es: "Obtené un puntaje honesto.",
    en: "Get an honest engineering score.",
  },
  intro: {
    es: "RepoLens revisa estructura, tests, documentación, automatización, dependencias e higiene, otorga puntos por categoría y lista exactamente qué arreglar. El puntaje es determinístico: el mismo repo siempre obtiene el mismo número.",
    en: "RepoLens inspects structure, tests, docs, automation, dependencies and hygiene, awards points per category, and lists exactly what to fix next. The score is deterministic — the same repo always gets the same number.",
  },
  inputLabel: { es: "Repositorio de GitHub", en: "GitHub repository" },
  run: { es: "Analizar", en: "Run audit" },
  analyzing: { es: "Analizando…", en: "Analyzing…" },
  try: { es: "Probá:", en: "Try:" },
  genericError: {
    es: "Algo salió mal. Intentá de nuevo.",
    en: "Something went wrong. Try again.",
  },
  footerLeft: { es: "RepoLens · .NET 10 + React · Clean Architecture", en: "RepoLens · .NET 10 + React · Clean Architecture" },
  footerRight: {
    es: "Las reglas corren sin conexión · el resumen con IA es opcional",
    en: "Heuristic rules run offline · AI summary is optional",
  },
  repository: { es: "Repositorio", en: "Repository" },
  files: { es: "archivos", en: "files" },
  breakdown: { es: "Desglose del puntaje", en: "Score breakdown" },
  findings: { es: "Hallazgos", en: "Findings" },
  total: { es: "en total", en: "total" },
  all: { es: "Todos", en: "All" },
  noFindingsTitle: {
    es: "Sin hallazgos. El repositorio está muy bien.",
    en: "No findings. This repository is in great shape.",
  },
  noFindingsSub: {
    es: "Todas las reglas otorgaron el puntaje completo.",
    en: "Every rule awarded full points.",
  },
  scoreLabel: { es: "puntaje / 100", en: "score / 100" },
  aiTitle: { es: "Revisión con IA", en: "AI review" },
  aiOn: { es: "activa", en: "enabled" },
  aiOff: { es: "apagada", en: "off" },
  aiPriorities: { es: "Prioridades", en: "Priorities" },
  aiEnableHintPrefix: {
    es: "La auditoría determinística de arriba corre totalmente sin conexión. Habilitá el resumen con IA definiendo",
    en: "The deterministic audit above runs fully offline. Enable the AI summary by setting",
  },
  aiEnableHintSuffix: { es: "en la API.", en: "on the API." },
  aiNeverChanges: {
    es: "El resumen nunca modifica el puntaje.",
    en: "Narration never changes the score.",
  },
} satisfies Record<string, L>;

export type DictKey = keyof typeof dict;

type Ctx = {
  lang: Lang;
  setLang: (lang: Lang) => void;
  t: (key: DictKey) => string;
  pick: (value: L) => string;
  pickList: (value: LList) => string[];
};

const LangContext = createContext<Ctx | null>(null);

export function LangProvider({ children }: { children: ReactNode }) {
  const [lang, setLangState] = useState<Lang>("es");

  useEffect(() => {
    const stored = window.localStorage.getItem(STORAGE_KEY);
    if (stored === "es" || stored === "en") {
      queueMicrotask(() => setLangState(stored));
      return;
    }
    if (navigator.language && !navigator.language.toLowerCase().startsWith("es")) {
      queueMicrotask(() => setLangState("en"));
    }
  }, []);

  useEffect(() => {
    document.documentElement.lang = lang;
  }, [lang]);

  const setLang = useCallback((next: Lang) => {
    setLangState(next);
    window.localStorage.setItem(STORAGE_KEY, next);
  }, []);

  const t = useCallback((key: DictKey) => dict[key][lang], [lang]);
  const pick = useCallback((value: L) => value[lang], [lang]);
  const pickList = useCallback((value: LList) => value[lang], [lang]);

  const value = useMemo(() => ({ lang, setLang, t, pick, pickList }), [lang, setLang, t, pick, pickList]);

  return <LangContext.Provider value={value}>{children}</LangContext.Provider>;
}

export function useLang() {
  const ctx = useContext(LangContext);
  if (!ctx) throw new Error("useLang must be used inside LangProvider");
  return ctx;
}
