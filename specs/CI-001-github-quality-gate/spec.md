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


## Constitution Check — PASS
- §5 Spec First: spec.md creado antes del workflow (commit 7cc6ccc).
- §14 Docs=State: spec y PR #60 reflejan lo hecho.
- §19 Convergence: alcance = AC de #51; sin deploy/releases.
- §20: este bloque.

## Evidencia AC
1. Workflow existe: .github/workflows/build-and-test.yml
2. Build automático en PR/push: https://github.com/Magoocito/MatchEdge/actions/runs/46709896164/job/142866164358
3. Tests de MatchEdge.sln corren: artifact test-results (.trx) en la corrida verde
4. Falla => rojo: https://github.com/Magoocito/MatchEdge/actions/runs/46706567484/job/142854228634 (4843d79); revert f70f556 vuelve a verde; ruleset en main exige build-and-test
5. Sin secretos ni rutas C:\: revisado en el yml