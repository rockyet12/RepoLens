export type Severity = "Info" | "Low" | "Medium" | "High";

export type Category =
  | "Structure"
  | "Testing"
  | "Documentation"
  | "Automation"
  | "Dependencies"
  | "Hygiene";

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
  title: string;
  detail: string;
  recommendation: string;
};

export type AiReview = {
  summary: string;
  priorities: string[];
  enabled: boolean;
};

export type AuditResult = {
  summary: AuditSummary;
  breakdown: ScoreBreakdown[];
  findings: Finding[];
  ai: AiReview;
};

export async function reviewRepository(repository: string): Promise<AuditResult> {
  const response = await fetch("/api/reviews", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ repository }),
  });

  if (!response.ok) {
    let message = `Request failed (${response.status}).`;
    try {
      const body = await response.json();
      if (body?.error) message = body.error;
      else if (body?.title) message = body.title;
    } catch {
      // keep the default message
    }
    throw new Error(message);
  }

  return response.json() as Promise<AuditResult>;
}
