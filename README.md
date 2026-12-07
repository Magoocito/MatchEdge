![build-and-test](https://github.com/Magoocito/MatchEdge/actions/workflows/build-and-test.yml/badge.svg)

# MatchEdge

Experimental .NET backend that collects football match data and odds to explore betting analytics. Personal research project.

## Status

Experimental (constitution §2). The repo has 297 xUnit test cases in `tests/`; CI runs them on every pull request. Some core services (`BankrollManager`, `OrchestratorService`, `PipelineWorker`) have no tests yet. Backtests (Liga 1 Perú 2023–2025, `docs/KNOWN_ISSUES.md`) show the betting market outperforms the current models; no model is validated.

## Architecture

Clean Architecture in four projects, dependencies pointing inward:

- `MatchEdge.Domain`: models for matches, teams, stats and odds.
- `MatchEdge.Application`: use cases and abstractions (e.g. `ValueBetCalculator`).
- `MatchEdge.Infrastructure`: EF Core (SQLite), external data clients, background services, scoring.
- `MatchEdge.Api`: ASP.NET Core Web API with Swagger.

Probability, value and scoring logic live in Application and Infrastructure, not in Domain.

## Tech stack

- .NET 8 (app, UnitTests) and .NET 9 (InfrastructureTests, most tools)
- ASP.NET Core Web API, Swagger (Swashbuckle)
- EF Core 8 with SQLite
- Microsoft Playwright (browser automation)
- xUnit, GitHub Actions

## Project structure

```
src/      Api, Application, Domain, Infrastructure
tests/    UnitTests (net8), InfrastructureTests (net9)
tools/    Experimental console utilities (not in the solution)
specs/    Specs per change
data/     Local datasets used by tools
```

## Getting started

Requirements: .NET 8 SDK and .NET 9 SDK.

```powershell
dotnet build MatchEdge.sln -c Release
dotnet test MatchEdge.sln -c Release
powershell src\MatchEdge.Api\bin\Release\net8.0\playwright.ps1 install
dotnet run --project src\MatchEdge.Api
# Swagger: http://localhost:5272/swagger
```

To run without the background collector:

```powershell
dotnet run --project src\MatchEdge.Api --Pipeline:LegacyWorker:Enabled=false
```

### Warnings

- `PipelineWorker` starts with the host. Every hour between 10:00 and 22:00 UTC it runs the daily pipeline: Playwright against FootyMetrics. Disable it with `Pipeline:LegacyWorker:Enabled=false`.
- SofaScore is not part of that startup. Its reads come from a use case that fetches `https://www.sofascore.com/api/v1/` inside a Chrome session started beforehand (Cloudflare; not headless, not cloud-ready).
- Experimental, personal use only. Check each site's terms before running it.

## Database

EF Core (`MatchEdgeDbContext`), `FmSnapshotStore` and `FmOutcomeStore` share one connection string: `ConnectionStrings:Default`.

`src/MatchEdge.Api/appsettings.json` keeps a relative path (`Data Source=matchedge.db`) so CI does not depend on a machine-specific file.

Local development overrides that value in `appsettings.Development.json`, which is not committed. Point `Default` at the SQLite file you want both EF and the FootyMetrics stores to use.

The Windows Service does not load the Development file. Set an absolute path in the `appsettings.json` deployed with the service, or set the environment variable `ConnectionStrings__Default`.

## Engineering approach

- Non-trivial behavior changes start with a spec (constitution §5). Specs live in `specs/` with goal, scope, acceptance criteria and non-goals.
- Project rules: `.specify/memory/constitution.md`.
- CI: `.github/workflows/build-and-test.yml` builds and tests `MatchEdge.sln` in Release on every pull request and push to `main`. The repository ruleset requires this check to merge into `main`.

## Where we're heading

The code already compares an estimated probability with the odds (edge and expected value) in `ValueBetCalculator` and `FootyMetricsScoringEngine`. Research in progress: estimating the market value of odds and detecting surebets (not implemented). No model is validated.

