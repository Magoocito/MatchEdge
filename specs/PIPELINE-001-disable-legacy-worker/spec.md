# PIPELINE-001 — Disable FootyMetrics PipelineWorker by default

Refs #68

## Goal
Que MatchEdge no ejecute el scraping automático de FootyMetrics salvo que se active de forma explícita. FootyMetrics ya no se usa como fuente; los datos históricos se conservan.

## Scope
- `PipelineWorker`: `Pipeline:LegacyWorker:Enabled` pasa a estar apagado por defecto (antes, si faltaba la configuración, estaba encendido).
- Tests del comportamiento apagado y encendido.
- README: descripción del worker y comando de arranque.

## Comportamiento

| `Pipeline:LegacyWorker:Enabled` | Antes | Después |
|---|---|---|
| ausente | encendido | apagado |
| `false` (cualquier capitalización) | apagado | apagado |
| `true` (cualquier capitalización) | encendido | encendido |
| cualquier otro valor (`1`, `yes`, vacío) | encendido | apagado |

- Apagado: no resuelve `IOrchestratorService`, no ejecuta el pipeline y registra en el log el valor recibido, o que no está configurado.
- Encendido: sin cambios (intervalo de 1 h, ventana 10:00–22:00 UTC, mismos argumentos del pipeline).

## Acceptance Criteria
- [x] Con la configuración ausente o en `false`, el worker no ejecuta el pipeline y lo registra en el log.
- [x] Con `true`, mantiene el comportamiento actual.
- [x] Hay tests para ausente, `false` y `true`, sin conectarse a FootyMetrics.
- [x] README actualizado.
- [x] CI en verde.

## Non-Goals
- Borrar código de FootyMetrics.
- Tocar o borrar datos de `matchedge.db`.
- Cambiar los endpoints manuales de FootyMetrics.
- Investigar el resultado `0 picks`.
- Elegir una nueva fuente de datos.

## Decisiones
- Solo `true` activa el worker: un valor mal escrito deja el scraping apagado (constitution §10, fail-closed).
- `PipelineWorker` recibe un `TimeProvider` opcional, con `TimeProvider.System` por defecto. Es el único cambio de producción para tests: sin él, el resultado dependería de la hora a la que corran. `Program.cs` no cambia.

## Estrategia de tests
- Nivel: unit, en `tests/MatchEdge.UnitTests/PipelineWorkerTests.cs` (ese proyecto ya referencia Infrastructure y `Microsoft.Extensions.Configuration`; no se añaden paquetes).
- `IOrchestratorService` falso que cuenta llamadas y guarda argumentos; reloj fijo; sin red, Playwright ni base de datos.
- Los casos apagados usan un reloj dentro de la ventana, para que solo el flag explique que no haya ejecución.
- Regresión: suite completa de `MatchEdge.sln` comparada con el baseline.
- Manual: arranque de la API en `Production` sin el flag, con una base SQLite temporal.

## Riesgos
- Un despliegue que dependa del default anterior deja de recolectar sin error. Mitigación: el log lo dice al arrancar y el README explica cómo activarlo.
- `docs/HANDOFF_REVIEW.md` y `docs/REPORT_P3.md` describen el default anterior (`true`). Son registros históricos y no se modifican.

## Constitution Check — PASS
- §5 Spec First: esta spec se escribe antes de implementar.
- §6 Small Changes: una sola intención; sin refactors.
- §7 Explicit Architecture: el reloj entra por constructor, no como estado global.
- §9 Testing as Evidence: niveles definidos arriba; baseline tomado antes del cambio.
- §10 Fail Closed: ausente o valor no reconocido = apagado.
- §11 Observability: el estado apagado queda en el log con su causa.
- §14 Docs=State: README se actualiza; `docs/STATE.md` no describe el worker.
- §17 Ready: goal, scope, AC, non-goals, tests y riesgos definidos.
- §1–§3, §13: no aplican; no cambian datos, modelos ni análisis.

## Evidencia AC
SDK local: 11.0.101 (compila `net10.0`), configuración Debug.

| Medida | Baseline | Después |
|---|---|---|
| `dotnet build MatchEdge.sln` errores | 0 | 0 |
| `dotnet build MatchEdge.sln` warnings | 13 | 13 (mismos mensajes) |
| UnitTests passed/failed/skipped | 163/0/0 | 172/0/0 |
| InfrastructureTests passed/failed/skipped | 135/0/0 | 135/0/0 |

1. Apagado por defecto: tests `Worker_SettingAbsent_*` y `Worker_SettingIsNotTrue_*` (`false`, `False`, vacío, `1`, `yes`). Arranque real con `ASPNETCORE_ENVIRONMENT=Production`, `--no-launch-profile` y sin el flag → log `PipelineWorker disabled: Pipeline:LegacyWorker:Enabled=(not set). Set it to true to enable the worker.`
2. Encendido con `true`: test `Worker_SettingIsTrue_*` (`true`, `True`, `TRUE`) comprueba una llamada con `maxFixtures: 50, topPicksPerFixture: 10, topPicksOverall: 30`. Los mismos casos pasaban con la lógica anterior. No se arrancó la API con el worker encendido.
3. Tests sin red: `IOrchestratorService` falso y reloj fijo. Contra la lógica anterior fallaban 6 de 9: ausente, vacío, `1` y `yes` ejecutaban el pipeline; `false` y `False` solo por el nuevo texto del log.
4. README: worker apagado por defecto, cómo activarlo, arranque sin flag, y recuento de tests (307).
5. CI: build-and-test en verde en el PR #69.
