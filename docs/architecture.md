# Architecture

RepoLens follows Clean Architecture. The dependency direction is enforced by project
references: `Api → Infrastructure → Application → Domain`. Domain references nothing.

## Layers

### Domain (`src/RepoLens.Domain`)

The scoring model, and only that. No I/O, no framework types.

- `RepoSnapshot` — immutable view of a repository tree (paths + sizes). All rules read it.
- `IAuditRule` / `AuditEvaluator` — a rule awards points in one category and emits findings;
  the evaluator composes them, clamps the total to 100 and orders findings by severity.
- `ScoreWeights` — the single source of truth for the category maxima (25/20/20/20/8/7 = 100).
- `LanguageDetector` — deterministic language inference from file extensions.

A rule cannot overspend its category cap; the evaluator also re-clamps, so a buggy rule can
never push the score above 100.

### Application (`src/RepoLens.Application`)

Ports and the use case.

- `IRepoProvider` — fetch a `RepoSnapshot` for a `RepoRef`.
- `IAuditNarrator` — optional natural-language layer. Returns `AiReview.Disabled` when absent.
- `ReviewRepositoryHandler` — parse input, fetch, evaluate, narrate. If narration throws, the
  deterministic audit is returned anyway (`catch` → `Disabled`).

### Infrastructure (`src/RepoLens.Infrastructure`)

Adapters.

- `GitHubRepoProvider` — one round-trip to the git-trees endpoint, retry with exponential
  backoff on 403/429, status mapping to `RepoNotFoundException` / `RepoProviderException`.
- `OpenAiAuditNarrator` — chat-completions with a JSON response contract; any failure → `Disabled`.
- `DemoRepoProvider` — fixed embedded tree for offline demos and CI.

### Api (`src/RepoLens.Api`)

Minimal API. One endpoint, explicit error mapping, CORS for the Vite origin.

## Design decisions

- **Rules over ML.** Explainability beats cleverness for a score people act on.
- **Determinism.** Identical snapshot → identical audit. No randomness, no clock in the rules.
- **AI as a garnish.** The LLM writes prose; it never awards points. This keeps the number
  trustworthy and the product usable with zero external keys.
- **Fail soft.** Missing narrator, offline GitHub, rate limits: the demo path still works.
