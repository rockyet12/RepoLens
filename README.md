# RepoLens

[![CI](https://github.com/rockyet12/RepoLens/actions/workflows/ci.yml/badge.svg)](https://github.com/rockyet12/RepoLens/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-4fd1c5.svg)](LICENSE)
[![.NET 10](https://img.shields.io/badge/.NET-10-512bd4.svg)](https://dotnet.microsoft.com)
[![React 19](https://img.shields.io/badge/React-19-61dafb.svg)](https://react.dev)

**An honest engineering audit for any GitHub repository.** · **Una auditoría honesta para cualquier repositorio de GitHub.**

Paste a repository URL and get a deterministic 0–100 score across six dimensions, with a concrete list of what to fix next.

The web app is fully bilingual (Spanish and English): the interface, the findings, and the AI summary all switch language in place, with no extra request.

**[English](#english) · [Español](#español)**

---

<h2 id="english">English</h2>

The score is produced by explicit rules that run offline, so the same repository always gets
the same number. An optional AI layer adds a written summary on top — it never changes the score.

```
paste github.com/owner/repo  →  score 56 / 100 (D)  →  9 findings with recommendations
```

### Why this exists

Most "repo health" tools are a black box. RepoLens is the opposite: every point is traceable
to a rule you can read, and the whole audit runs without calling an LLM or even the network
when you use the built-in demo data. That makes the result explainable, testable and cheap.

### How the score works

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

### Architecture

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

### Running it

**Backend**

```bash
dotnet test                       # 37 tests, all green
dotnet run --project src/RepoLens.Api --urls http://localhost:5080
```

**Frontend**

```bash
cd web
npm ci --include=dev
npm run dev                       # http://localhost:5173, proxies /api to the API
```

**Everything with Docker**

```bash
docker compose up --build
```

**Offline demo**

Set `GitHub__UseDemoData=true` (or `GITHUB__USEDEMODATA=true` in Docker) to serve a realistic
embedded repository with zero network calls — useful for demos and for CI without tokens.

**Optional keys**

| Variable | Effect |
| --- | --- |
| `GitHub__Token` | raises the GitHub rate limit, enables private repos |
| `OpenAi__ApiKey` | enables the written AI summary |

See [`.env.example`](.env.example). Neither key is required.

### API

`POST /api/reviews`

```json
{ "repository": "https://github.com/rockyet12/Gunter-Bar" }
```

Returns the summary, per-category breakdown, findings, and the optional AI review.
Errors: `400` invalid reference, `404` repository not found, `502` upstream failure.

`GET /health` → `{ "status": "ok" }`

### Tests

The suite covers the rules, the evaluator, the reference parser, language detection and the
use case (with fake ports, no network):

```bash
dotnet test
```

### Roadmap

- [ ] Weight rules by repository age and size
- [ ] Compare a repo against its own history (score trend)
- [ ] Persist audits in PostgreSQL with a shareable link
- [ ] Roslyn-based checks for C# projects (actual code smells, not just file presence)

---

<h2 id="español">Español</h2>

El puntaje lo produce un motor de reglas explícitas que corre sin conexión, así que el mismo
repositorio siempre obtiene el mismo número. Una capa opcional de IA agrega un resumen escrito
encima — y nunca modifica el puntaje.

```
pegás github.com/usuario/repo  →  score 56 / 100 (D)  →  9 hallazgos con recomendaciones
```

### Por qué existe

La mayoría de las herramientas de "salud de repositorio" son una caja negra. RepoLens es lo
contrario: cada punto es rastreable hasta una regla que podés leer, y toda la auditoría corre
sin llamar a un LLM ni a la red cuando usás los datos de demostración incluidos. Eso hace que
el resultado sea explicable, testeable y barato.

### Cómo se calcula el puntaje

Cada categoría tiene un máximo fijo. Las reglas suman puntos dentro de su categoría y emiten
hallazgos; el evaluador suma esos puntos y acota el total a 100.

| Categoría | Máx. | Qué revisa |
| --- | --- | --- |
| Testing | 25 | proyecto de tests, archivos de test, configuración de cobertura |
| Estructura | 20 | carpeta de código, higiene del root, manifiesto de build, carpetas por capas |
| Documentación | 20 | README, licencia, documentación extendida, plantilla de entorno |
| Automatización | 20 | workflow de CI, contenedores, entorno reproducible |
| Dependencias | 8 | archivo de lock, toolchain fijado |
| Higiene | 7 | `.gitignore`, `.editorconfig`, sin artefactos de build versionados |

Calificaciones: **A** ≥ 90, **B** ≥ 80, **C** ≥ 70, **D** ≥ 55, **E** el resto.

Las reglas viven en [`src/RepoLens.Domain/Rules`](src/RepoLens.Domain/Rules): seis clases
pequeñas, una por categoría. Agregar una regla no toca a las demás.

### Arquitectura

Clean Architecture, con las dependencias apuntando hacia adentro:

```
RepoLens.Api              superficie Minimal API, CORS, mapeo de errores
  └── RepoLens.Infrastructure   cliente de GitHub, narrador con IA, registro de DI
        └── RepoLens.Application  caso de uso, parser, contratos de proveedor/narrador
              └── RepoLens.Domain reglas, evaluador de puntaje, entidades
```

- **Domain** no tiene dependencias. Es lógica pura y contiene todo el modelo de puntaje.
- **Application** define los puertos (`IRepoProvider`, `IAuditNarrator`) y el caso de uso
  `ReviewRepositoryHandler`. Si falla el narrador, la petición nunca falla.
- **Infrastructure** implementa los puertos: un cliente del árbol de GitHub con reintentos y
  backoff, un narrador de OpenAI que degrada a "deshabilitado" sin clave, y un proveedor demo.
- **Api** mapea los errores de dominio a 400/404/502 y nada más.

### Cómo correrlo

**Backend**

```bash
dotnet test                       # 37 tests, todos en verde
dotnet run --project src/RepoLens.Api --urls http://localhost:5080
```

**Frontend**

```bash
cd web
npm ci --include=dev
npm run dev                       # http://localhost:5173, redirige /api a la API
```

**Todo con Docker**

```bash
docker compose up --build
```

**Demo sin conexión**

Poné `GitHub__UseDemoData=true` (o `GITHUB__USEDEMODATA=true` en Docker) para servir un
repositorio realista embebido, sin ninguna llamada de red — útil para demos y para CI sin token.

**Claves opcionales**

| Variable | Efecto |
| --- | --- |
| `GitHub__Token` | sube el límite de la API de GitHub y habilita repos privados |
| `OpenAi__ApiKey` | habilita el resumen escrito por IA |

Mirá [`.env.example`](.env.example). Ninguna clave es obligatoria.

### API

`POST /api/reviews`

```json
{ "repository": "https://github.com/rockyet12/Gunter-Bar" }
```

Devuelve el resumen, el desglose por categoría, los hallazgos y la revisión opcional de IA.
Errores: `400` referencia inválida, `404` repositorio no encontrado, `502` falla del upstream.

`GET /health` → `{ "status": "ok" }`

### Tests

La suite cubre las reglas, el evaluador, el parser de referencias, la detección de lenguajes y
el caso de uso (con dobles de prueba, sin red):

```bash
dotnet test
```

### Roadmap

- [ ] Ponderar las reglas por antigüedad y tamaño del repositorio
- [ ] Comparar un repo contra su propio historial (tendencia del puntaje)
- [ ] Persistir auditorías en PostgreSQL con un enlace compartible
- [ ] Chequeos con Roslyn para proyectos C# (code smells reales, no solo presencia de archivos)

---

## Licencia / License

MIT — ver [LICENSE](LICENSE) / see [LICENSE](LICENSE).
