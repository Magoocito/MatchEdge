# CHORE-001 — Clean .gitignore for scraping/test leftovers

**Feature Branch**: `chore/001-gitignore`

**Input**: Issue #61

## Goal

Keep `git status` clean of scraping/test run leftovers.

## Scope

- Add to `.gitignore`: `chrome-profile-*-run*/`, `pw-run-*/`, `arb/`, `footy/`, `tmp/`.
- Untrack the files already tracked under `tmp/` with `git rm --cached` (they stay on disk).

## Acceptance Criteria

- [ ] `.gitignore` covers the listed paths.
- [ ] `git status` shows no untracked files from those paths.
- [ ] `tmp/` files no longer tracked; no file deleted from disk.
- [ ] CI `build-and-test` green.

## Non-Goals

- No changes to `data/` (used by `tools/AuditScores` and documented in BASE-001).
- No code or workflow changes.

## Constitution Check

**Constitution Check: PASS**

- §5 Spec First: this spec (`specs/CHORE-001-gitignore-cleanup/spec.md`) is the specification for the change and was written before `.gitignore` was edited.
- §14 Docs=State: the spec records the ignore rules and the `tmp/` untrack. Product behavior is unchanged, so `docs/STATE.md` stays the current-state record and is not rewritten.
- §19 Convergence: scope is issue #61 acceptance criteria only. `data/` is untouched.
- §20 declared: this section declares the check.
