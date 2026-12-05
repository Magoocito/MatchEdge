# CONFIG-001 — Read FM stores DB path from configuration

## Context
Program.cs crea `FmSnapshotStore` y `FmOutcomeStore` con la ruta fija `C:\Services\MatchEdge\matchedge.db`. En cambio, EF usa `ConnectionStrings:Default` (`Data Source=matchedge.db`, relativa al cwd). Por eso hoy hay dos bases: la real en `C:\Services` (~429 MB) y una casi vacía en `src/MatchEdge.Api` (~1.7 MB).

## Goal
Una sola connection string configurable, compartida por EF y los dos stores.

## Scope
- Los stores reciben `ConnectionStrings:Default` desde configuración.
- Ninguna ruta fija de DB en `src/`.
- README: sección Database explica cómo apuntar a la DB local vía `appsettings.Development.json`.

## Acceptance Criteria
- [ ] Ninguna ruta de DB fija en `src/`.
- [ ] EF y los dos stores usan la misma connection string.
- [ ] Test verifica que los stores reciben la connection string configurada.
- [ ] CI `build-and-test` verde.
- [ ] README actualizado.

## Non-Goals
- No migrar, mover ni fusionar archivos .db.
- No cambiar el esquema.
- No tocar `tools/`.

## Constitution Check
Pendiente (se marca PASS antes de cerrar).