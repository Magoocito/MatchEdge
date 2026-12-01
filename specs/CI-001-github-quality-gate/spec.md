# CI-001 — GitHub Quality Gate

Refs #51

## Goal
Introduce a minimal automated quality gate for MatchEdge pull request

## Scope
- Workflow `.github/workflows/build-and-test.yml`
- Trigger: pull_request y push a main
- Build y test de `MatchEdge.sln` en Release
- Resultados .trx como artifact

## Acceptance Criteria
- GitHub Actions workflows exists.
- Solution build runs automatically.
- Relevant automated test run.
- Falling build/tests produce a falling check.
- Workflow contains no secrets or machine-specific paths.

## Non-Goals
- No deployment pipeline.
- No production release automation.
- No broad infrastructure redesign.

## Decisiones
- Tests: se ejecutan todos los tests de `MatchEdge.sln` (UnitTests e InfrastructureTests), sin `--filter`. Motivo: desde PR #58 ningún test usa la `matchedge.db` local, red, secretos ni rutas `C:\`; todos usan memoria, fakes o archivos temporales.
- SDK: 8.0.x y 9.0.x. Motivo: `MatchEdge.InfrastructureTests` apunta a net9.0 y el resto de proyectos a net8.0; sin ambos SDK no compila la solución completa.


## Constitution Check
(se llena al cierre)