# Architecture · Arquitectura

**[English](#english) · [Español](#español)**

---

<h2 id="english">English</h2>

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

---

<h2 id="español">Español</h2>

RepoLens sigue Clean Architecture. La dirección de las dependencias la imponen las referencias
entre proyectos: `Api → Infrastructure → Application → Domain`. Domain no referencia a nadie.

## Capas

### Domain (`src/RepoLens.Domain`)

El modelo de puntaje, y solo eso. Sin I/O, sin tipos de frameworks.

- `RepoSnapshot` — vista inmutable del árbol de un repositorio (rutas + tamaños). Todas las reglas lo leen.
- `IAuditRule` / `AuditEvaluator` — una regla suma puntos en una categoría y emite hallazgos;
  el evaluador los compone, acota el total a 100 y ordena los hallazgos por severidad.
- `ScoreWeights` — fuente única de verdad de los máximos por categoría (25/20/20/20/8/7 = 100).
- `LanguageDetector` — inferencia determinística del lenguaje a partir de las extensiones.

Una regla no puede exceder el máximo de su categoría; el evaluador vuelve a acotar, así que una
regla con un bug nunca puede llevar el puntaje por encima de 100.

### Application (`src/RepoLens.Application`)

Puertos y caso de uso.

- `IRepoProvider` — obtiene un `RepoSnapshot` para un `RepoRef`.
- `IAuditNarrator` — capa opcional de lenguaje natural. Devuelve `AiReview.Disabled` si no está.
- `ReviewRepositoryHandler` — parsea la entrada, obtiene el snapshot, evalúa y narra. Si la
  narración falla, igual se devuelve la auditoría determinística (`catch` → `Disabled`).

### Infrastructure (`src/RepoLens.Infrastructure`)

Adaptadores.

- `GitHubRepoProvider` — un único ida y vuelta al endpoint de git-trees, reintentos con backoff
  exponencial ante 403/429, y mapeo de estados a `RepoNotFoundException` / `RepoProviderException`.
- `OpenAiAuditNarrator` — chat-completions con un contrato JSON de respuesta; cualquier falla → `Disabled`.
- `DemoRepoProvider` — árbol fijo embebido para demos sin conexión y CI.

### Api (`src/RepoLens.Api`)

Minimal API. Un endpoint, mapeo explícito de errores y CORS para el origen de Vite.

## Decisiones de diseño

- **Reglas antes que ML.** La explicabilidad le gana a la astucia cuando la gente actúa sobre un puntaje.
- **Determinismo.** Mismo snapshot → misma auditoría. Sin azar, sin reloj en las reglas.
- **La IA es un adorno.** El LLM escribe prosa; nunca otorga puntos. Eso mantiene el número
  confiable y el producto usable sin ninguna clave externa.
- **Falla suave.** Falta el narrador, GitHub sin conexión, límites de tasa: el camino de demo
  sigue funcionando.
