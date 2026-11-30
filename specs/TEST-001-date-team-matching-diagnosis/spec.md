# TEST-001 — Diagnose DateTeamMatchingIntegrationTests

**Feature Branch**: `cursor/docs-test-001-spec-0304`

**Created**: 2026-11-30

**Status**: In Review

**Input**: SDD paper trail for issue #50. Documentation only. Base is `main` at merge `6aca9dbe8190a52388f422129e7eedf36263f0bf`.

---

## 1. Purpose

This document records the diagnosis of the six failing `DateTeamMatchingIntegrationTests` and the remediation that already landed on `main`. It follows the constitution, in particular §5 (Specification Before Implementation), §9 (Testing as Evidence), §14 (Documentation as Current State), and §19 (SDD Convergence).

The diagnosis and the remediation both happened before this file existed. This spec records that sequence. It does not restate it as spec-first work, and it does not lower the constitution.

No production behavior is changed by this document.

---

## 2. Goal, Acceptance Criteria, Non-Goals

Source: [issue #50](https://github.com/Magoocito/MatchEdge/issues/50), read 30 Nov 2026. The issue body is still open. This pull request does not edit it.

### Goal

Determine the real cause of the six failing `DateTeamMatchingIntegrationTests` and classify each failure as PREEXISTING, INTRODUCED, or UNKNOWN.

### Acceptance Criteria (issue #50)

- Failing tests reproduced.
- Root cause documented.
- Each failure classified.
- No production behavior changed during diagnosis.
- Remediation work identified separately if needed.

The evidence for each item is in §10. On 30 Nov 2026 the issue body had only "Failing tests reproduced" checked. The other four boxes were still unchecked. This document does not change those boxes.

### Non-Goals

- No large refactor.
- No unrelated test cleanup.
- No feature implementation.

---

## 3. Reproduction

**When**: 30 Nov 2026, about 10:50 America/Lima.

**Who**: Daniel, locally.

**Code under test**:

| Ref | Commit | Role |
|-----|--------|------|
| `origin/main` | `4ec3aa6d7b3431492b1514f3e20d4a0ddcc975e6` | Base the run was compared against |
| `poc/surebet-calculator` | `2cbe72c` | Local HEAD, 1 commit ahead of `origin/main` |

That one commit only adds 3 Arbitrage files. `tests/MatchEdge.InfrastructureTests/DateTeamMatchingIntegrationTests.cs` had zero diff against `origin/main`.

**SDK**: 9.0.321.

**Result**: 8 tests. 2 passed. 6 failed.

| Test | Result | Message |
|------|--------|---------|
| `Matching_AlianzaLimaVsRealGarcilaso_FindsOdds` | Failed | `Assert.NotNull() Failure: Value is null` |
| `Matching_AlianzaUniversidadVsSportingCristal_FindsOdds` | Failed | `Assert.NotNull() Failure: Value is null` |
| `Matching_AccentedNames_FindsOdds` | Failed | `Assert.NotNull() Failure: Value is null` |
| `Matching_CalculatesProbabilitiesCorrectly` | Failed | `Assert.NotNull() Failure: Value is null` |
| `Matching_2024Season_WorksCorrectly` | Failed | `Assert.NotNull() Failure: Value is null` |
| `Matching_MultipleMatchesOnSameDate_FindsAll` | Failed | `Expected at least 2 matches on 2023-10-08, found 0` |
| `Matching_WrongDate_ReturnsNull` | Passed | `Assert.Null` |
| `Matching_NonexistentTeam_ReturnsNull` | Passed | `Assert.Null` |

The two passes are vacuous. Both assert `Assert.Null`. They passed because the lookup returned null, for the same reason the six failures returned null. They are not evidence that name, accent, or date matching works.

Primary write-up: [diagnosis comment on issue #50](https://github.com/Magoocito/MatchEdge/issues/50#issuecomment-7284744624).

---

## 4. Root Cause

The tests opened the gitignored real SQLite file `src/MatchEdge.Api/matchedge.db`.

| Fact | Value |
|------|--------|
| Path | `src/MatchEdge.Api/matchedge.db` |
| Git | gitignored |
| Size | 1,736,704 bytes |
| mtime | 4 Oct 2026, 11:36 America/Lima |
| `HistoricalOdds` rows | 0 |

`HistoricalOdds` also had 0 rows in the repo-root `matchedge.db` and in `C:\Services\MatchEdge\matchedge.db`. The `C:\Services\MatchEdge\matchedge.db` file has FM tables. These tests do not read those tables.

Matching by name, accents, or date was never exercised. The six failures are empty-table misses (`Value is null`, or `found 0`). They are not a demonstrated defect in `NormalizeTeamName` or in date comparison.

Writers of `HistoricalOdds` on `main`:

- `tools/DataImporter`
- `SqlHistoricalOddsService.Load`, reached through the `BacktestingController` CSV import

Why `HistoricalOdds` was never filled was **not determined**. That cause stays unknown. It is not one of the six test classifications in §5.

---

## 5. Classification

All six failures are **PREEXISTING**. None are INTRODUCED. None are UNKNOWN.

| Evidence | What it shows |
|----------|----------------|
| [BASE-001 spec §8](../BASE-001-post-p14-baseline/spec.md) | Same failure pattern on `main` `8858588` on 3 Nov 2026, with the same gitignored database |
| Database mtime | `src/MatchEdge.Api/matchedge.db` untouched since 4 Oct 2026 |
| Surebet commit `2cbe72c` | Does not touch `DateTeamMatchingIntegrationTests.cs` (zero diff vs `origin/main` at `4ec3aa6`) |

The constitution's name for the middle class is `INTRODUCED_BY_CHANGE`. Issue #50 calls that class INTRODUCED. No failure is in that class.

---

## 6. Remediation

Recorded under TEST-001. No separate issue was opened.

That is a process deviation. Principle §6 says extra work is documented, classified, and given its own debt item, then the original scope continues. The diagnosis comment headed the remediation as outside TEST-001 and as a separate issue if Daniel approved it. No such issue exists. Daniel accepted keeping the follow-up under TEST-001. This spec records that acceptance. It does not make the skipped issue the normal path.

What landed:

| Item | Value |
|------|--------|
| PR | [#58](https://github.com/Magoocito/MatchEdge/pull/58) `test(TEST-001): seed DateTeamMatching fixtures in SQLite memory` |
| Merged | 30 Nov 2026, 1:51 p.m. America/Lima |
| Merge commit | `6aca9dbe8190a52388f422129e7eedf36263f0bf` |
| Diff | 1 file (the test), +112 / −6 |
| Behavior | The test uses in-memory SQLite seeded with the rows the asserts expect |
| Unchanged | `NormalizeTeamName` and the app `DbContext` |

Results **reported by Daniel locally** (also checked in the PR #58 test plan). This document does not claim an independent run:

| Suite | Reported result |
|-------|-----------------|
| `DateTeamMatchingIntegrationTests` | 8/8 |
| `MatchEdge.InfrastructureTests` | 135/135 |
| `MatchEdge.UnitTests` | 162/162 |

PR #58's own constitution table marked §5 PASS and the PR global status PASS, on the grounds that the remediation path was documented under TEST-001. This spec does not adopt that reading. The spec file did not exist when #58 merged. §7 below is the feature-level check.

---

## 7. Constitution Check

Checked against `.specify/memory/constitution.md` version 1.0.0, principles 1–20. The constitution is unchanged.

There is no `plan.md` and no `tasks.md` for TEST-001. The check is declared here, after the diagnosis and after the remediation merge. That timing is itself the §5 result.

| Principle | Status | Evidence |
|-----------|--------|----------|
| 1. Evidence First | PASS | The observation is 0 rows in `HistoricalOdds` in the gitignored SQLite the tests opened. Name, accent, and date matching were not exercised and are not reported as a finding about those rules. Why the table was never filled is stated as not determined. |
| 2. Statistical Honesty | PASS | No probability, fair odds, edge, expected value, or `VALIDATED` model is claimed. `Matching_CalculatesProbabilitiesCorrectly` failed on a null value. The two `Assert.Null` passes are recorded as vacuous. |
| 3. Temporal Integrity | N/A | TEST-001 does not produce or change a pre-match analysis. |
| 4. Auditability and Reproducibility | PASS (partial) | §3 pins the 30 Nov 2026 run to commits, SDK, database size, and mtime. The six messages match the 3 Nov 2026 pattern in BASE-001 §8. Partial because the reason `HistoricalOdds` stayed empty was not determined, so that part of the history cannot be reconstructed from this record. |
| 5. Specification Before Implementation | **FAIL** | Issue #50 names `Spec: TEST-001`. This file is written after the diagnosis comment (30 Nov 2026) and after PR #58 merged. The constitution requires the spec before implementation. Recording the trail now does not convert that sequence into a pass. PR #58's table marked this principle PASS. That mark is not adopted here. |
| 6. Small, Reviewable Changes | PASS (partial) | Diagnosis changed no production behavior. Remediation is a separate pull request, one file, +112 / −6. Partial because the extra work did not get its own issue. Daniel accepted that deviation; it is recorded in §6 of this spec. |
| 7. Explicit Architecture | PASS | `NormalizeTeamName` and the app `DbContext` stayed unchanged. The test's input is an in-memory SQLite database seeded with the rows the asserts expect, in place of a hidden gitignored file. |
| 8. Opportunistic Refactoring | PASS | The non-goals held: no large refactor, no unrelated test cleanup, no feature. The remediation is a fixture change in the one test file. Production behavior stayed distinguishable from that change because production behavior was not modified. |
| 9. Testing as Evidence | PASS (partial) | All six failures are PREEXISTING, with the evidence in §5. None are INTRODUCED or UNKNOWN. Post-remediation totals are Daniel's local report (§6), not a GitHub check. Partial because there is still no independent CI gate ([#51](https://github.com/Magoocito/MatchEdge/issues/51) CI-001). |
| 10. Fail Closed on Critical Uncertainty | PASS (partial) | The six positive asserts failed in the open when the table was empty (`Value is null`, or `found 0`). Partial because `Matching_WrongDate_ReturnsNull` and `Matching_NonexistentTeam_ReturnsNull` passed on `Assert.Null` against that same empty table, so those two did not surface the missing rows. |
| 11. Observability Without Hiding Failures | PASS (partial) | The diagnosis states the empty table separately from the assertion text. Partial because a present gitignored file with 0 `HistoricalOdds` rows still surfaces as a null assert, not as an explicit empty-table error. Production behavior was left unchanged during diagnosis, by the issue's acceptance criteria. |
| 12. Source and Model Boundaries | PASS | The failure is located in the persistence read (`HistoricalOdds`). The writers on `main` are `tools/DataImporter` and `SqlHistoricalOddsService.Load` via the `BacktestingController` CSV import. No scraper, renderer, or controller took on a new responsibility in this work. |
| 13. Explicit Model Validation | PASS | No model changes status. Nothing is marked `VALIDATED`. |
| 14. Documentation as Current State | **FAIL** | This spec matches the diagnosis and the post-`6aca9db` test. `docs/STATE.md` line 23 still reports six preexisting `DateTeamMatchingIntegrationTests` failures, and the same line still reports 75/75, 149/149, and 103/109. `STATE.md` and `VISION.md` are not edited here. The divergence is debt for [#52](https://github.com/Magoocito/MatchEdge/issues/52) DOCS-001. The stale line is not "fixed" by rewriting this spec to agree with it. |
| 15. Token and Agent Efficiency | PASS | The record points at issue #50, the diagnosis comment, BASE-001 §8, and PR #58. |
| 16. Human Control of Architectural Decisions | PASS | Daniel ran the reproduction, accepted recording the remediation under TEST-001 without a new issue, and merged PR #58. The remediation does not change production architecture. |
| 17. Definition of Ready | PASS (partial) | Issue #50 stated the problem, goal, acceptance criteria, and non-goals before the diagnosis. Partial because PR #58 merged without its own spec or issue stating the fixture contract. This file records that contract afterwards. |
| 18. Definition of Done | PASS (partial) | The diagnosis criteria are met in the comment and in §10: reproduced, cause of the failures documented, each failure classified, no production change during diagnosis, remediation identified. Partial because the spec arrives after the merge, the empty-table cause is still not determined, `STATE.md` is not updated, there is no CI gate, and the post-fix totals are Daniel's local report. |
| 19. SDD Convergence | PASS (partial) | §8 is the convergence review. The merged remediation matches the decision Daniel accepted. Residuals stay listed there. Partial because `STATE.md` still does not describe `main`, and the real import path is no longer what these tests run. |
| 20. Governance | PASS | This spec does not amend the constitution. The accepted process deviation is marked in §5 and §6. It is not written as a new rule. |

**Global Constitution Check**: **FAIL** (2 fail, 8 partial, 9 pass, 1 N/A).

The two failures are §5 (spec written after the work) and §14 (`STATE.md` still describes the old test result). The other principles are not relaxed to offset those two.

---

## 8. SDD Convergence

Constitution §19. Compared after the fact: this spec, the diagnosis comment, and `main` at `6aca9db`.

### Spec versus implementation

| Question | Finding |
|----------|---------|
| Was everything in issue #50 done? | The diagnosis criteria are met (§10). The spec file itself is this pull request. |
| Did implementation include something the issue did not specify? | Yes. PR #58 changed the test to an in-memory seed. Issue #50 required the remediation to be identified, and its non-goals barred a feature and a large refactor. The merged change is one test file. It is the remediation, not a new product feature. |
| Did a premise change? | The failures are an empty `HistoricalOdds` table. They are not a demonstrated matching bug. That is the finding of the diagnosis. |
| Do the acceptance criteria still describe the right outcome? | Yes for the diagnosis. The fixture contract was not an acceptance criterion of issue #50. It is recorded in §6 from the merged pull request. |
| Which side is the decision? | The merged code at `6aca9db` is the accepted remediation. The diagnosis comment's "separate issue" wording was not what Daniel accepted. This spec follows the accepted decision and keeps the deviation visible. It does not edit the comment and it does not edit the test. |

### Residual debt

- These tests no longer cover the real `HistoricalOdds` import path (`tools/DataImporter` and `SqlHistoricalOddsService.Load` through the `BacktestingController` CSV import). They assert against rows seeded in memory.
- Why `HistoricalOdds` was empty in the gitignored databases was not determined.
- No CI gate yet. Follow-up: [#51](https://github.com/Magoocito/MatchEdge/issues/51) CI-001.
- `docs/STATE.md` line 23 is stale. Follow-up: [#52](https://github.com/Magoocito/MatchEdge/issues/52) DOCS-001. This change does not edit `STATE.md` or `VISION.md`.
- No separate remediation issue was opened. Accepted by Daniel. Not opened by this pull request either.

`STATE.md` does not reflect `main` on the test line. The correct side of that contradiction is the code on `main` after `6aca9db`, plus Daniel's local totals in §6. `STATE.md` is the stale side. Correcting it is left to #52, because this task does not edit that file.

---

## 9. Stale operational lines

Searched `specs/` and `docs/` for text that says `DateTeamMatchingIntegrationTests` must be excluded, that the tests require `matchedge.db`, or that says `Run DataImporter`.

| Location | Result |
|----------|--------|
| `specs/001-post-p14-baseline/plan.md` | Does not exist. Not created. |
| `specs/001-post-p14-baseline/quickstart.md` | Does not exist. Not created. |
| `specs/001-post-p14-baseline/research.md` | Does not exist. Not created. |
| `specs/BASE-001-post-p14-baseline/spec.md` §6.5, §7, §8 | Historical 3 Nov 2026 evidence, including the clean-checkout message `Run DataImporter first` and the requirement on `src/MatchEdge.Api/matchedge.db` for that run. Annotated in place. The 3 Nov sentences stay as the record of that run. Each annotation states that since `6aca9db` / PR #58 the test uses an in-memory fixture. |
| `docs/REPORT_P5.md` line 34 | P5-era note that the six tests failed. It does not say to exclude them, to require `matchedge.db`, or to run DataImporter. Left unchanged. |
| `docs/STATE.md` line 23 | Stale. Not edited. Listed for #52 in §8. |
| `docs/VISION.md` | No matching line. Not edited. |

---

## 10. Acceptance Criteria Checklist

| Criterion | Status | Evidence |
|-----------|--------|----------|
| Failing tests reproduced | Met | [Diagnosis comment](https://github.com/Magoocito/MatchEdge/issues/50#issuecomment-7284744624), reproduction table. Same six messages as [BASE-001 §8](../BASE-001-post-p14-baseline/spec.md) on 3 Nov 2026. Local detail in §3. |
| Root cause documented | Met | [Diagnosis comment](https://github.com/Magoocito/MatchEdge/issues/50#issuecomment-7284744624), section "Causa inmediata". Summary in §4. The cause of the empty table was not determined; that limit is part of the record. |
| Each failure classified | Met | All six PREEXISTING. None INTRODUCED. None UNKNOWN. [Diagnosis comment](https://github.com/Magoocito/MatchEdge/issues/50#issuecomment-7284744624), section "Clasificación", and §5. |
| No production behavior changed during diagnosis | Met | The diagnosis comment records a read-only pass. The only later code change on this trail is PR #58, which touches the test file only (+112 / −6) at [`6aca9db`](https://github.com/Magoocito/MatchEdge/commit/6aca9dbe8190a52388f422129e7eedf36263f0bf). `NormalizeTeamName` and the app `DbContext` are unchanged. |
| Remediation identified separately if needed | Met, with the recorded deviation | Identified in the diagnosis comment under "Remediación". Carried out in [PR #58](https://github.com/Magoocito/MatchEdge/pull/58), merged under TEST-001. No separate issue was opened. Daniel accepted that deviation (§6). |

---

## Assumptions

- This pull request is documentation only, as requested for the TEST-001 paper trail.
- Application code, tests, project files, databases, `docs/STATE.md`, and `docs/VISION.md` stay untouched.
- Issue #50 stays open. This document references it. It does not close it.
- Daniel's 8/8, 135/135, and 162/162 figures are his local report, as written in the PR #58 test plan. They are not a result from this environment.

## Provenance

- Issue #50 body, read from GitHub on 30 Nov 2026.
- Diagnosis comment: https://github.com/Magoocito/MatchEdge/issues/50#issuecomment-7284744624 (created 2026-11-30T16:29:09Z).
- BASE-001 §8 at `main` `6aca9db`, for the 3 Nov 2026 comparison.
- PR #58 merged 2026-11-30T18:51:11Z (`6aca9dbe8190a52388f422129e7eedf36263f0bf`), 1 file, +112 / −6.
- Writer names checked on that same `main`: `tools/DataImporter/Program.cs` inserts `HistoricalOdds`; `SqlHistoricalOddsService.Load` is called from `BacktestingController` on CSV import.
- This environment had no `dotnet` SDK. `dotnet test` was not run here.

---

## References

- Issue: https://github.com/Magoocito/MatchEdge/issues/50
- Diagnosis comment: https://github.com/Magoocito/MatchEdge/issues/50#issuecomment-7284744624
- Remediation PR: https://github.com/Magoocito/MatchEdge/pull/58
- Merge commit: https://github.com/Magoocito/MatchEdge/commit/6aca9dbe8190a52388f422129e7eedf36263f0bf
- Prior evidence: `specs/BASE-001-post-p14-baseline/spec.md` §8
- Constitution: `.specify/memory/constitution.md`
- CI follow-up: https://github.com/Magoocito/MatchEdge/issues/51
- Docs follow-up: https://github.com/Magoocito/MatchEdge/issues/52
