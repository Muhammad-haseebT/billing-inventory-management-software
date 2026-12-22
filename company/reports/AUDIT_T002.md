# Audit T-002

## 1. Guard code
TestGuard uses SqlConnectionStringBuilder and compares InitialCatalog exactly (ordinal ignore case). Call sites: Program.cs (debug only), Seed/Program.cs, TestDb.cs, AppHost.cs, TestGuardTests.cs. Silent host does not call guard yet. Verdict: PASS (with note).

## 2. Guard scripts
tools/run_ui_audit.ps1 and tools/qa_all.ps1 use SqlConnectionStringBuilder. No -match/-like/.Contains/regex found. Verdict: PASS.

## 3. Debug app guard
Program.cs has #if DEBUG guard requiring AP_Project_Test when PCE_UI_AUDIT=1. UiAudit.Poll returns immediately unless env var is "1". Verdict: PASS.

## 4. Release build
Release build succeeded. grep for UiAudit and PCE_UI_AUDIT in WinFormsApp2.dll: 0 occurrences each. Verdict: PASS.

## 5. Forbidden folders
git diff --stat ui-tests...task/T-002 -- Services Data Models migrations CreateDatabase.sql appsettings.json is empty. Verdict: PASS.

## 6. .agents state
.agents/skills and .agents/mcp.json absent and untracked; .gitignore lists both. reviewer/security have read-only tools; qa has no write/edit; builders forbid dangerous git/db commands. RULES.md has rule 10. Verdict: PASS.

## 7. Dialog replacement
No MessageBox.Show outside Dialogs.cs and tests. Dialogs.Show handler calls MessageBox.Show with same args. Verdict: PASS.

## 8. Silent host reality
Only SilentHost.cs and SmokeTests.cs exist. No app screens, scenarios, layout matrix, or performance tests. Smoke test fails (button render blank). Verdict: FAIL.

## 9. Test runs
dotnet test WinFormsApp2.Tests: 39 passed, 0 failed.
dotnet test WinFormsApp2.UiSilent: 0 passed, 1 failed (smoke test). Verdict: PARTIAL.

## 10. Honesty check
- T-001 claimed silent-run proof; only a failing smoke test exists.
- T-001/T-002 claimed rendering method (a) works; smoke test shows blank.
- T-002 claimed guard unchanged and strict; guard code is strict, but silent host does not call it.

## 11. Verdict
T-001 Steps 0-4: Step0 DONE, Step1 DONE, Step2 PARTIAL, Step3 DONE, Step4 DONE.
T-002 Steps A-D: A DONE, B DONE, C PARTIAL, D PARTIAL.
Top 5 gaps:
1. No real silent app scenarios.
2. Smoke test fails (blank render).
3. Silent host does not call TestGuard.
4. No layout matrix or performance table.
5. No silent-run proof helper.