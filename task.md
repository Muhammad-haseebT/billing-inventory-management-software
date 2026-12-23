# Task checkpoint — Prompt A: Integrate redesign + Phase 1, WinForms best practices

Status: **DONE**. Branch `integrate/ui-phase1`, working tree clean, local commits only, nothing pushed.
Last checked: 2026-12-21. Re-verified on this date: build clean, 26/26 tests pass.

Use this file to resume if a session expires. Read it first, then `design/INTEGRATION_PROGRESS.md` and
`design/INTEGRATION_RESULT.md`.

## Rules that must stay true

1. Never run anything against database `AP_Project`. Never open or print `appsettings.json`,
   connection strings, passwords or env values.
2. Local commits only. No push, `reset --hard`, clean or history rewrite.
3. Logic comes from `fix/phase1`; layout/styling comes from `ui/redesign`. Do not lose either.
4. Do not change `Services\`, `Data\`, `Models\`, `migrations\`, `CreateDatabase.sql` or
   `WinFormsApp2.Tests\`, except `Services\DashboardService.cs` (redesign file, read-only queries).
5. Never claim something works unless you ran it. Mark the rest UNVERIFIED.
6. Prompt B is a separate read-only audit by another agent. Do NOT do Prompt B here.

## Environment notes (resume)

- `dotnet`: `"$USERPROFILE/.dotnet-sdk8/dotnet.exe"` (SDK 8.0.428). The machine only has .NET 9 globally,
  so launched `WinFormsApp2.exe` needs `DOTNET_ROOT="$USERPROFILE/.dotnet-sdk8"`.
- Terminal is Git Bash on Windows. Root: `D:\sem 5 AP and HCICG\WinFormsApp2`.
- SQL Server on `localhost`. Test DB: `AP_Project_Test` (created earlier). `AP_TEST_CONNECTION` is NOT a
  User/Machine env var; set it only for the test/harness process (Windows auth, DB `AP_Project_Test`):
  `Server=localhost;Database=AP_Project_Test;Integrated Security=True;TrustServerCertificate=True;`
  (do not print the value). `TestDb` refuses any other database name.
- `logs\app.log` is created next to the exe (`bin\Debug\net8.0-windows\logs\app.log`); gitignored.

## Commits on `integrate/ui-phase1` (from `fix/phase1` at `94eb6f6`)

| Commit | Message | Content |
|---|---|---|
| `75aa11f` | `merge: ui/redesign into fix/phase1` | merge + conflict resolution + `AccountService.cs` |
| `78e2fd8` | `fix: async read-only screens, inline validation, accessibility and step 4 UI bugs` | Step 3 + Step 4 code |
| `9831550` | `docs: integration result, step 3 and step 4 changes` | `design/INTEGRATION_RESULT.md`, `design/INTEGRATION_PROGRESS.md` |
| (next commit) | `docs: add task.md checkpoint and close integration progress` | `task.md`, progress final checkbox |

## Checklist (all Prompt A steps)

### Step 1 — Integrate — DONE (`75aa11f`)

- [x] Created `integrate/ui-phase1` from clean `fix/phase1`; `git merge ui/redesign`.
- [x] Conflicts (7): `Form1.cs`, `Form2.cs`, `Invoice.cs`, `Ledger.cs`, `overall.cs`, `UserControl2.cs`
  (`using` conflicts -> kept both `Services` and `UI`/`UI.Controls`); `sell.cs` (2 hunks
  `ResetAfterSale()` vs inline UI reset -> kept `ResetAfterSale()` and moved
  `panelEditBanner.Visible = false;` into it).
- [x] Auto-merged `sell.cs`, `upledger.cs`, `addproduct.cs`, `stock.cs`, `Form3.cs`, `UserControl1.cs`,
  designer files checked by reading: Phase 1 logic + redesign layout/style both kept.
- [x] Regression grep: `Form2.cs` wrote accounts directly -> moved to new root helper
  `AccountService.cs` (`Register`, `UsernameExists`); `Form2.cs` now calls `AccountService.Register`.
- [x] Build: 0 errors, 0 warnings. Tests: 26/26 passed.
- [x] Other greps clean: `ex.Message` only in `ValidationException` catches (`addproduct.cs`,
  `sell.cs`, `stock.cs`, `upledger.cs`) and controlled `Program.cs:66` startup messages; `double`/`float`
  only in `UI/Controls/BarChart.cs` and `GradientPanel.cs`; no form writes; all designer events have handlers.

### Step 2 — GUI smoke test on `AP_Project_Test` only — DONE

- [x] Fresh schema via existing test filter `FreshInstall_MatchesMigratedSchema_AndSeedsNoAccount`.
  (Note: the other `FreshSchemaTests` test leaves the migrated schema with 0 sample products; run the
  fresh-install test before GUI/harness checks.)
- [x] Launched exe with process-scoped `ConnectionStrings__DefaultConnection` (guard blocks `AP_Project`)
  and `DOTNET_ROOT`: window `PC Emporium - Login`, responding, no `logs\app.log` after 10 s.
- [x] Temporary off-screen harness in system temp (deleted): all screens load, 3 sample products shown,
  inline errors set (Login, Register, Add Product, Stock, Update Ledger, Sell), `ClearInputRow` works,
  `Form3` shows.

### Step 3 — WinForms best practices — DONE (`78e2fd8`)

- [x] Designer safety: new styling/validation/accessibility in `.cs` via `ApplyDesign()`; new helper
  `UI/ValidationUi.cs`. Only designer edit: BUG-036 dead print components removed from
  `sell.Designer.cs` + `sell.resx` (no layout change).
- [x] `ErrorProvider` inline validation: `Form1.cs` (Login), `Form2.cs` (Register), `addproduct.cs`,
  `stock.cs`, `upledger.cs`, `sell.cs` (same rules as before; service `ValidationException` dialogs kept).
- [x] Async read-only loading: `Services/DashboardService.cs` (`LoadAsync`, `ToListAsync`),
  `UserControl1.cs`, `UserControl2.cs`, `Invoice.cs`, `Ledger.cs`, `overall.cs` — WaitCursor, search box
  disabled, re-enabled in `finally`, 300 ms debounce + `CancellationTokenSource`, stale results ignored.
  No write path became async.
- [x] Accessibility: `AccessibleName` via `ApplyDesign()` on all forms/screens; tab order fixed in
  `addproduct.cs`, `stock.cs`, `upledger.cs`; Ctrl+1..9 nav and F9 Complete Sale (`Form3.cs`);
  Esc clears cart input row (`Form3.cs` -> `sell.ClearInputRow()`, also `SellInput_KeyDown`).
- [x] No MVP/MVVM/DI introduced.

### Step 4 — Cheap UI bugs — DONE (`78e2fd8`)

- [x] BUG-011 fixed: logout shows existing hidden `Form1.f` and closes shell; `Form1.cs` no longer exits
  when `Form3` closes; `_loggingOut` skips exit prompt (`Form3.cs`).
- [x] BUG-020 fixed: `Form3.cs` subscribes `Form3_FormClosing` (confirm on shell only);
  `Form2_FormClosing` removed.
- [x] BUG-036 fixed: removed unused `printDocument1`/`printPreviewDialog1` from `sell.Designer.cs` and
  `sell.resx`.
- [x] Already fixed by `ui/redesign` (verified in merged code, no change needed): BUG-029 (dead screens
  deleted), BUG-030 (old search buttons hidden), BUG-031 (Products headers ID/NAME/QTY/RETAIL, COST hidden),
  BUG-032 (no ghost `ledger1`), BUG-035 (Add Product "Retail Price" label), BUG-037 (Form3 TabIndex 1..10).

### Final output — DONE

- [x] `design/INTEGRATION_RESULT.md` written (conflicts, build/test output, rule 4 evidence, Step 3/4
  changes with path:line, BUG status, UNVERIFIED list, 15 manual steps).
- [x] `design/INTEGRATION_PROGRESS.md` checkbox list kept up to date.
- [x] Rule 4 evidence (`git diff --stat fix/phase1 HEAD -- Services Data Models migrations WinFormsApp2.Tests`):

```
 Services/DashboardService.cs | 193 +++++++++++++++++++++++++++++++++++++++++++
 1 file changed, 193 insertions(+)
```

  Only `Services/DashboardService.cs` differs; nothing in `Data\`, `Models\`, `migrations\`,
  `CreateDatabase.sql`, `WinFormsApp2.Tests\`.

## Verification commands (re-run to confirm)

```bash
"$USERPROFILE/.dotnet-sdk8/dotnet.exe" build WinFormsApp2.sln -v minimal
export AP_TEST_CONNECTION="Server=localhost;Database=AP_Project_Test;Integrated Security=True;TrustServerCertificate=True;"
"$USERPROFILE/.dotnet-sdk8/dotnet.exe" test WinFormsApp2.Tests/WinFormsApp2.Tests.csproj --no-build -v minimal
git diff --stat fix/phase1 HEAD -- Services Data Models migrations WinFormsApp2.Tests
```

Last results (2026-12-21): build `Build succeeded. 0 Warning(s) 0 Error(s)`; tests
`Passed! - Failed: 0, Passed: 26, Skipped: 0, Total: 26`; rule 4 diff shows only `Services/DashboardService.cs`.

## UNVERIFIED (do not claim these work)

- Visual appearance of any screen and ErrorProvider icon/tooltip rendering.
- Real mouse/keyboard interaction, tab traversal, Ctrl+1..9, F9, Esc from every focus point.
- Debounce feel and wait cursor in real use.
- Real save flows through the UI (services only covered by tests).
- Logout click (BUG-011) and shell close confirmation (BUG-020): flow read by code; not clicked.
- FormClosing behaviour of Form2 / Form1; register/login with valid data; dashboard after real login.
- Real database `AP_Project` migration (never connected to it).
- Performance with a large database (BUG-022 fix not measured).

## Remaining work (not part of Prompt A)

- Prompt B: independent read-only audit -> `audit_report\10_INTEGRATION_AUDIT.md` (another agent).
- Real-database migration (`AP_Project`) is a separate manual operation; see
  `audit_report/09_PHASE1_RESULT.md` for backup + migration steps.
- No open Prompt A items.
