# Contributing · Cómo contribuir

Thanks for taking a look. This is primarily a portfolio project, so the most useful
contribution is a clear bug report or a well-argued suggestion.

Gracias por mirar. Es ante todo un proyecto de portafolio, así que la contribución más útil
es un reporte de bug claro o una sugerencia bien argumentada.

## Getting started · Primeros pasos

```bash
dotnet test
dotnet run --project src/RepoLens.Api --urls http://localhost:5080

cd web && npm ci --include=dev && npm run dev
```

## Rules · Reglas

- Keep the domain free of framework references. New behaviour belongs behind a port.
- Every new rule in `src/RepoLens.Domain/Rules` must ship with tests and cannot exceed its
  category maximum. The evaluator re-clamps, but the rule should be correct on its own.
- The AI layer never awards points. If a change lets the model influence the score, it will
  be rejected.
- Run `dotnet test`, `npm run build` and `npx eslint src` (in `web`) before opening a PR.

- Mantené el dominio libre de referencias a frameworks. El comportamiento nuevo va detrás de un puerto.
- Cada regla nueva en `src/RepoLens.Domain/Rules` debe venir con tests y no puede superar el
  máximo de su categoría. El evaluador vuelve a acotar, pero la regla debe ser correcta por sí sola.
- La capa de IA nunca otorga puntos. Un cambio que deje al modelo influir en el puntaje se rechaza.
- Corré `dotnet test`, `npm run build` y `npx eslint src` (en `web`) antes de abrir un PR.

## Commits · Commits

Conventional Commits (`feat:`, `fix:`, `test:`, `docs:`, `chore:`), one logical change per commit.

Conventional Commits (`feat:`, `fix:`, `test:`, `docs:`, `chore:`), un cambio lógico por commit.
