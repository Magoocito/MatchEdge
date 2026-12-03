# DOCS-001 — GitHub Project Presentation

Issue: #52
Branch: docs/001-readme

## Goal

Redesign the public MatchEdge README so another developer can understand the project, architecture, stack, current status and how to run it within a few minutes.

## Scope

- Rewrite `README.md` only.
- Describe only what exists today in `main` (verifiable from code and commands).
- Short "Where we're heading" section: research on estimating market value of odds and detecting surebets. No validated model yet.

## Acceptance Criteria

- [x] README accurately reflects the post-P14 baseline.
- [x] Concise project description.
- [x] Architecture overview.
- [x] Technology stack.
- [x] Project structure.
- [x] Getting started.
- [x] Engineering approach.
- [x] Current experimental/validation status stated accurately.
- [x] Internal phase history is not dumped into the public README.

## Non-Goals

- No marketing claims.
- No fabricated model validation.
- No application-code changes.

## Trazabilidad
| AC | Evidencia |
|---|---|
| Description | BASE-001 (#49) |
| Architecture | MatchEdge.sln + revisión de carpeta Domain |
| Stack | .csproj de src/, tests/, tools/ |
| Structure | Get-ChildItem de la raíz |
| Getting started | build/test/run probados en Windows; launchSettings perfil http (5272); playwright install probado 02-dic-2026 |
| Engineering | constitution.md §5, build-and-test.yml, ruleset main-quality-gate |
| Status | BASE-001, CI, constitución §2, docs/KNOWN_ISSUES.md |
| Where we're heading | Investigación; sin código de surebets |

## Notes
- STATE.md desactualizado (P12): fuera de alcance.
- FootyMetrics: revisar términos del sitio antes de scrapear.
- Sin modelo validado (constitución §2).
- Unificar net8/net9: issue futuro.
- Dominio anémico: Domain solo tiene modelos; la lógica (ValueBetCalculator, Poisson, scoring) vive en Application/Infrastructure. Posible refactor en issue aparte.
- Ruta fija C:\Services\MatchEdge\matchedge.db: moverla a configuración (issue futuro).
- Fallo del pipeline ("Pipeline result: False | 0 picks"): causa desconocida, issue aparte.

## Constitution Check — PASS
- §5 Spec First: este spec antecede al cambio.
- §14 Docs=State: el README describe solo lo que existe en main.
- §19 Convergence: alcance = AC de #52; sin cambios de código.
- §2: estado Experimental, sin afirmar validación.