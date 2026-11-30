# RepoLens

**An honest engineering audit for any GitHub repository.** Paste a repository URL and get a
deterministic 0–100 score across six dimensions, with a concrete list of what to fix next.

The score is produced by explicit rules that run offline, so the same repository always gets
the same number. An optional AI layer adds a written summary on top — it never changes the score.

```
paste github.com/owner/repo  →  score 56 / 100 (D)  →  9 findings with recommendations
```

## Why this exists

Most "repo health" tools are a black box. RepoLens is the opposite: every point is traceable
to a rule you can read, and the whole audit runs without calling an LLM or even the network
when you use the built-in demo data. That makes the result explainable, testable and cheap.

## How the score works

Each category has a fixed maximum. Rules award points inside their category and emit
findings; the evaluator sums the points and clamps the total to 100.

| Category | Max | What it checks |
| --- | --- | --- |
| Testing | 25 | test project, test files, coverage config |
| Structure | 20 | source folder, root hygiene, build manifest, layered folders |
| Documentation | 20 | README, license, extended docs, environment template |
| Automation | 20 | CI workflow, containers, reproducible environment |
| Dependencies | 8 | lock file, pinned toolchain |
| Hygiene | 7 | `.gitignore`, `.editorconfig`, no tracked build artifacts |

Grades: **A** ≥ 90, **B** ≥ 80, **C** ≥ 70, **D** ≥ 55, **E** otherwise.

The rules live in [`src/RepoLens.Domain/Rules`](src/RepoLens.Domain/Rules) — six small classes,
one per category. Adding a rule never touches the others.

## Architecture

Clean Architecture, dependencies point inward:

```
RepoLens.Api              Minimal API surface, CORS, error mapping
  └── RepoLens.Infrastructure   GitHub client, AI narrator, DI wiring
        └── RepoLens.Application  use case, parser, provider/narrator contracts
              └── RepoLens.Domain rules, score evaluator, entities
```

- **Domain** has no dependencies. It is pure logic and holds the entire scoring model.
- **Application** defines the ports (`IRepoProvider`, `IAuditNarrator`) and the
  `ReviewRepositoryHandler` use case. Narration failures never fail the request.
- **Infrastructure** implements the ports: a GitHub tree client with retry/backoff, an
  OpenAI narrator that degrades to "disabled" without a key, and a demo provider.
- **Api** maps domain errors to 400/404/502 and nothing more.

## Running it

### Backend

```bash
dotnet test                       # 37 tests, all green
dotnet run --project src/RepoLens.Api --urls http://localhost:5080
```

### Frontend

```bash
cd web
npm ci --include=dev
npm run dev                       # http://localhost:5173, proxies /api to the API
```

### Everything with Docker

```bash
docker compose up --build
```

### Offline demo

Set `GitHub__UseDemoData=true` (or `GITHUB__USEDEMODATA=true` in Docker) to serve a realistic
embedded repository with zero network calls — useful for demos and for CI without tokens.

### Optional keys

| Variable | Effect |
| --- | --- |
| `GitHub__Token` | raises the GitHub rate limit, enables private repos |
| `OpenAi__ApiKey` | enables the written AI summary |

See [`.env.example`](.env.example). Neither key is required.

## API

`POST /api/reviews`

```json
{ "repository": "https://github.com/rockyet12/Gunter-Bar" }
```

Returns the summary, per-category breakdown, findings, and the optional AI review.
Errors: `400` invalid reference, `404` repository not found, `502` upstream failure.

`GET /health` → `{ "status": "ok" }`

## Tests

The suite covers the rules, the evaluator, the reference parser, language detection and the
use case (with fake ports, no network):

```bash
dotnet test
```

## Roadmap

- [ ] Weight rules by repository age and size
- [ ] Compare a repo against its own history (score trend)
- [ ] Persist audits in PostgreSQL with a shareable link
- [ ] Roslyn-based checks for C# projects (actual code smells, not just file presence)

## License

MIT — see [LICENSE](LICENSE).
