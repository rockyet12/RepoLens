export type Severity = "Info" | "Low" | "Medium" | "High";

export type Category =
  | "Structure"
  | "Testing"
  | "Documentation"
  | "Automation"
  | "Dependencies"
  | "Hygiene";

export type LocalizedText = { es: string; en: string };
export type LocalizedList = { es: string[]; en: string[] };

export type AuditSummary = {
  repository: string;
  defaultBranch: string;
  primaryLanguage: string;
  fileCount: number;
  score: number;
  grade: string;
};

export type ScoreBreakdown = {
  category: Category;
  earned: number;
  max: number;
};

export type Finding = {
  id: string;
  category: Category;
  severity: Severity;
  title: LocalizedText;
  detail: LocalizedText;
  recommendation: LocalizedText;
};

export type AiReview = {
  summary: LocalizedText;
  priorities: LocalizedList;
  enabled: boolean;
};

export type AuditResult = {
  summary: AuditSummary;
  breakdown: ScoreBreakdown[];
  findings: Finding[];
  ai: AiReview;
};

type ErrorBody = { error?: string; title?: string; detail?: string };

export async function reviewRepository(repository: string): Promise<AuditResult> {
  const response = await fetch("/api/reviews", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ repository }),
  });

  if (!response.ok) {
    let message = `Request failed (${response.status}).`;
    try {
      const body = (await response.json()) as ErrorBody;
      message = body.error ?? body.title ?? body.detail ?? message;
    } catch {
      // keep the default message
    }
    throw new Error(message);
  }

  return response.json() as Promise<AuditResult>;
}
