# UPGRADE-001 — Unify all projects on .NET 10 (LTS)

Refs #66

## Goal
Unificar todos los proyectos de MatchEdge en .NET 10 (LTS hasta nov 2028). .NET 8 y 9 quedaron sin soporte el 10 nov 2026; hoy el repo mezcla `net8.0` y `net9.0`.

## Scope
- TFM `net10.0` en todos los proyectos de `src/`, `tests/` y `tools/`.
- Paquetes `Microsoft.*` (EF Core, Extensions, Data.Sqlite, Hosting.WindowsServices) alineados a la última 10.x estable.
- CI (`.github/workflows/build-and-test.yml`) con .NET 10 (`dotnet-version: 10.0.x`).
- README: actualizar tech stack (.NET 10, EF Core 10).

## Acceptance Criteria
- [x] No queda ningún `net8.0` ni `net9.0` en ningún `.csproj`.
- [x] `dotnet build` sin errores nuevos respecto al baseline.
- [x] `dotnet test`: los mismos tests que el baseline, 0 failed.
- [x] La API arranca y `/swagger` abre con `Pipeline:LegacyWorker:Enabled=false`.
- [ ] CI en verde.

## Non-Goals
- Refactors o cambios de lógica.
- Arreglar warnings preexistentes.
- Actualizar paquetes no `Microsoft.*` (xUnit, Playwright, Swashbuckle, coverlet, etc.) salvo que sea necesario para compilar.
- PIPELINE-001 (desactivar el worker de FootyMetrics).
- Windows Service / despliegue.
- Migraciones de datos.

## Decisiones
- `Microsoft.NET.Test.Sdk` y `Microsoft.Playwright` quedan fuera de la alineación: no siguen la numeración de .NET (no existe 10.x relacionado con el runtime).
- Las versiones flotantes `8.0.*` se fijan a la versión exacta 10.x para builds reproducibles.

## Constitution Check — Pendiente

## Evidencia AC
SDK local: 11.0.101 (compila `net10.0`). Paquetes `Microsoft.*` → 10.0.16 (última 10.x estable en NuGet).

| Medida | Baseline (net8/net9) | Después (net10.0) |
|---|---|---|
| `dotnet build MatchEdge.sln` errores | 0 | 0 |
| `dotnet build MatchEdge.sln` warnings | 13 (Infrastructure) | 13 (idénticos) |
| UnitTests passed/failed/skipped | 163/0/0 (net8.0) | 163/0/0 (net10.0) |
| InfrastructureTests passed/failed/skipped | 135/0/0 (net9.0) | 135/0/0 (net10.0) |
| tools/ (10, fuera de la sln) errores | 0 | 0 |

1. Sin net8/net9: búsqueda `net[89]\.0` en `*.csproj` → 0 coincidencias.
2. Build: `Compilación correcta. 13 Advertencia(s) 0 Errores`; diff de warnings baseline vs después vacío.
3. Tests: `Superado: 163, Total: 163 - MatchEdge.UnitTests.dll (net10.0)`; `Superado: 135, Total: 135 - MatchEdge.InfrastructureTests.dll (net10.0)`.
4. API: `dotnet run --project src\MatchEdge.Api --Pipeline:LegacyWorker:Enabled=false` → log `PipelineWorker disabled via Pipeline:LegacyWorker:Enabled=false.`, `Now listening on: http://localhost:5272`; `/swagger` → HTTP 200 text/html; `/swagger/v1/swagger.json` → HTTP 200, OpenAPI 3.0.1, 93 paths.
5. CI: pendiente de la corrida del PR.

Observaciones (no bloquean AC, fuera de alcance):
- tools MatchAnalysis, SegmentAnalysis, ValueAnalysis: nuevo `NU1510` (System.Text.Json ya viene en el framework net10). No se toca: no es `Microsoft.*` y compila.
- ValueAnalysis: `NU1903` en System.Text.Json 10.0.11, ya presente en el baseline.
- `.vscode/launch.json` (sin versionar) apunta a `bin/Debug/net8.0`; `docs/DIAGNOSTICO_ACTUAL.md` y `docs/BACKTEST_RESULTS.md` mencionan .NET 8.
