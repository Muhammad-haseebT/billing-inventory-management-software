# Audit fixes result (NEW-001 to NEW-008)

Branch: `integrate/ui-phase1` (local commits only, nothing pushed).
Start commit: `6c0c700`; audit: `audit_report/10_INTEGRATION_AUDIT.md`.
Rules kept: nothing ran against `AP_Project`; `appsettings.json` was never opened; tests/harness/smoke used only `AP_Project_Test`; no migration, `CreateDatabase.sql`, `Models`, `SaleService`, `PaymentService` or `ProductService` change.

## Commit list

| Commit | Message |
|---|---|
| `9fe4a53` | `docs: add integration audit report and fix progress list` |
| `12b72fb` | `fix: single login form lifecycle (NEW-001)` |
| `f2a2010` | `fix: saving guards and AccountService (NEW-002, NEW-004)` |
| `157dd44` | `chore: remove dead handlers, dispose CTS, startup exception type (NEW-003, 005, 006, 007)` |
| `bc91db8` | `docs: correct integration result (NEW-008)` |
| this commit | `docs: add audit fixes result` |

---

## Fix status per NEW ID

### NEW-001 — Fixed (`12b72fb`)

- `UI/AppExit.cs:11-26`: one exit path `AppExit.IfNoVisibleForm` / `AppExit.Exit`; exits only when no other real form is visible (`Toast` is ignored).
- `Form1.cs:76-82`: `button1_Click` only opens `Form2` and hides `Form1`; old `form2.FormClosed += Application.Exit` removed.
- `Form2.cs:23,74-101,146-153`: `Form2_FormClosed` calls `AppExit.IfNoVisibleForm`; Back button and successful register show the existing `Form1.f` (`ShowExistingLogin`, `:89-97`) and close `Form2`; no `new Form1()` remains in the app.
- `Form3.cs:17-22,162-171,188-198,265-281`: exit prompt uses the `ConfirmExitPrompt` seam; `Form3_FormClosed` calls `AppExit.IfNoVisibleForm`; logout shows the existing `Form1.f` and closes the shell (no `new Form1()`).
- Removed unwired `Form3.iconButton6_Click_1` (`Application.Exit` duplicate).
- Re-checked wiring: `Form2` designer `button1`/`button2` subscriptions still exist; no designer file edited.

### NEW-002 — Fixed (`f2a2010`)

- `addproduct.cs:10,79-81,128-129,154-158`: `_isSaving` guard, primary button disabled while saving, `finally` restores both.
- `stock.cs:10,95-97,126-127,145-149`: same pattern.
- `Form2.cs:14,107-109,140-141,166-170`: same guard for register; `finally` re-enables the button only when the form is not disposed (register success closes the form).
- Validation, toast and dialogs kept; Form2 shows `ValidationException.Message` ("Username already exists") via its existing plain dialog.

### NEW-003 — Fixed (`157dd44`, plus `12b72fb`)

Re-checked each method with grep (no designer subscription, no code `+=`, no other reference) before deleting:

- `Form1.cs` `pictureBox2_Click`, `Form2.cs` `pictureBox2_Click`
- `Form3.cs` `label1_Click`, `iconButton6_Click`, `iconButton7_Click`, `iconButton7_Click_1`, `stock1_Load`, `iconButton6_Click_2` (`iconButton6_Click_1` with `Application.Exit()` was removed in `12b72fb`)
- `Invoice.cs` `textBox1_TextChanged`
- `UserControl2.cs` `iconButton2_Click`
- `sell.cs` `dataGridView1_CellStateChanged`
- Wired handlers with the same names in other files (for example `sell.iconButton6_Click`, `Ledger.label1_Click`) were kept.

### NEW-004 — Fixed (`f2a2010`)

- Root `AccountService.cs` deleted; new `Services/AccountService.cs:12-52` (`namespace WinFormsApp2.Services`, `public`).
- `Register` (`:21-48`): duplicate pre-check (`:27-28`) and insert (`:30-36`) run in one transaction; unique-key SQL errors 2601/2627 are caught (`:38-42`, `:50-51`) and mapped to `ValidationException("Username already exists")`; other errors roll back and rethrow. `UsernameExists` removed (unused). BCrypt hashing unchanged (`:33`).
- `Form2.cs:144,155-158`: calls `AccountService.Register`; catches `ValidationException` and shows its message.
- New `WinFormsApp2.Tests/AccountServiceTests.cs:10-63`: BCrypt hash test (`:10`), duplicate validation test (`:24`), parallel same-username race test (`:36`).

### NEW-005 — Fixed (`157dd44`)

- `UserControl1.cs:28,83-88,144-147,166-171`
- `UserControl2.cs:31,76-81,97-100,146-149,170-175`
- `Invoice.cs:33,87-92,108-111,162-165,186-191`
- `Ledger.cs:29,73-78,94-97,153-156,177-182`
- `overall.cs:29,73-78,94-97,145-148,169-174`
- Previous `CancellationTokenSource` is cancelled and disposed when replaced; the current one is cancelled and disposed in the control `Disposed` event; `ObjectDisposedException` is caught where the old load ends. Stale-result guard (`IsDisposed || token.IsCancellationRequested || version != _loadVersion`) unchanged.

### NEW-006 — Fixed (`157dd44`)

- `Services/DashboardService.cs`: unused `Load()` removed; `LoadAsync` remains (`:56`). Still read-only (`AsNoTracking`, `ToListAsync`).

### NEW-007 — Fixed (`157dd44`)

- New `Services/StartupException.cs:8` (`StartupException : InvalidOperationException`).
- `Program.cs:50-53` throws `StartupException` for missing config; `:61-68` catches it and shows its message (inner exception logged); `:69-76` catches every other exception with `AppLog` + generic message + Error ID.
- `Data/SchemaCheck.cs:14,32,38`: both controlled startup cases throw `StartupException`.
- `WinFormsApp2.Tests/FreshSchemaTests.cs:34`: assertion changed from `Assert.Throws<InvalidOperationException>` to `Assert.Throws<StartupException>` because xUnit `Assert.Throws<T>` requires the exact type (the first run failed with "Exception type was not an exact match"; the test still checks the same migration hint and passes on the new schema). This is the only edit to an existing test file; it was required to keep the schema guard test passing.

### NEW-008 — Fixed (`bc91db8`)

- `design/INTEGRATION_RESULT.md`: `PdfDialog` -> `PrintDialog` (`:224`, `sell.cs:599-611`); tab-order refs corrected to `Form1.cs:47-48` / `Form2.Designer.cs:269,296` (`:203`); `UserControl1.cs` load/cancel/accessibility refs corrected (`:187`, `:193`, `:199`); "Post-audit fixes" table added (`:13-30`).

---

## Step 1 harness scenarios (temporary off-screen harness, outside project, deleted)

Run at final code state (after all fixes) against `AP_Project_Test`; each scenario is a separate process using the real `Application.Run(new Form1())`, with a watchdog. The harness seeds one test account and one test customer (see note below).

| Scenario | Result | Observed output |
|---|---|---|
| A: start, close login -> exit | **Pass** (exit 0) | `A: before close visibleForms=1 open=[Form1:visible]` -> `HARNESS A LOOP_ENDED exit=True visibleForms=0 openForms=[]` |
| B: start, Create account, Back, close login -> exit | **Pass** (exit 0) | `B: after Create account loginVisible=False form2Visible=True visibleForms=1 open=[Form1:hidden, Form2:visible]`; `B: after Back loginVisible=True loginSame=True form2Open=False visibleForms=1 open=[Form1:visible]`; `LOOP_ENDED exit=True visibleForms=0 openForms=[]` |
| C: start, Create account, register valid user, back at login, close login -> exit | **Pass** (exit 0) | `C: after register loginVisible=True loginSame=True form2Open=False accountRows=1 visibleForms=2 open=[Form1:visible, Toast:visible]`; `LOOP_ENDED exit=True visibleForms=0 openForms=[]` |
| D: login, shell, Logout, close login -> exit | **Pass** (exit 0) | `D: after logout loginVisible=True loginSame=True shellsOpen=0 visibleForms=1 open=[Form1:visible]`; `LOOP_ENDED exit=True visibleForms=0 openForms=[]` |
| E: login, shell, X + Yes -> exit; X + No -> shell stays | **Pass** (exit 0) | `E: after X + No shellVisible=True shellDisposed=False visibleForms=2 open=[Form1:hidden, Form3:visible, Toast:visible]`; after X + Yes `LOOP_ENDED exit=True visibleForms=0 openForms=[]` (Yes/No answered through the `ConfirmExitPrompt` seam, not a real click) |
| F: login, Logout, login again -> one shell, no extra forms | **Pass** (exit 0) | `F: after logout loginVisible=True shellsOpen=0 open=[Form1:visible]`; `F: after logout + login again shells=1 form1Count=1 form2Count=0 visibleForms=1 open=[Form1:hidden, Form3:visible]`; `LOOP_ENDED exit=True visibleForms=0` |
| G: start, Create account, close Form2 with X -> clean exit / login visible | **Pass** (exit 0) | `G: before X loginVisible=False form2Visible=True visibleForms=1 open=[Form1:hidden, Form2:visible]`; `LOOP_ENDED exit=True visibleForms=0 openForms=[]` |

Harness note: with an empty `customer` table, logging in on a fresh-install schema blocks in a modal `MessageBox` ("No data found") from `upledger.cs:85-89` while `Form3` constructs its controls. This is pre-existing behaviour outside NEW-001..NEW-008 and was not changed. The harness seeds one customer to let the shell finish loading. Scenario E confirms the shell stays after `No` and exits after `Yes`; the real modal dialog itself was not clicked.

---

## Final build (real output)

Command: `"$USERPROFILE/.dotnet-sdk8/dotnet.exe" build WinFormsApp2.sln -v minimal`

```
  Determining projects to restore...
  All projects are up-to-date for restore.
  WinFormsApp2 -> D:\sem 5 AP and HCICG\WinFormsApp2\bin\Debug\net8.0-windows\WinFormsApp2.dll
  WinFormsApp2.Tests -> D:\sem 5 AP and HCICG\WinFormsApp2\WinFormsApp2.Tests\bin\Debug\net8.0-windows\WinFormsApp2.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.20
BUILD_EXIT=0
```

## Final tests (real output)

Command: `AP_TEST_CONNECTION` set for the test process only (`AP_Project_Test`); `"$USERPROFILE/.dotnet-sdk8/dotnet.exe" test WinFormsApp2.Tests/WinFormsApp2.Tests.csproj --no-build -v minimal`

```
Test run for D:\sem 5 AP and HCICG\WinFormsApp2\WinFormsApp2.Tests\bin\Debug\net8.0-windows\WinFormsApp2.Tests.dll (.NETCoreApp,Version=v8.0)
VSTest version 17.11.2 (x64)

Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    29, Skipped:     0, Total:    29, Duration: 5 s - WinFormsApp2.Tests.dll (net8.0)
TEST_EXIT=0
```

29 tests = 26 existing + 3 new `AccountServiceTests`; the existing schema-guard test passes after its exact-type assertion update (`FreshSchemaTests.cs:34`).

---

## Step 5 smoke test on `AP_Project_Test` (real output)

1. Fresh schema: `dotnet test ... --filter "FullyQualifiedName~FreshInstall_MatchesMigratedSchema_AndSeedsNoAccount"` -> `Passed! - Failed: 0, Passed: 1, Skipped: 0, Total: 1` (`FRESH_EXIT=0`).
2. Launched `bin\Debug\net8.0-windows\WinFormsApp2.exe` with process-scoped `ConnectionStrings__DefaultConnection` copied from `AP_TEST_CONNECTION` (script aborted if it contained `Database=AP_Project;`) and `DOTNET_ROOT` set to the local .NET 8 SDK; PowerShell script in temp, deleted after use:

```
LOG_BEFORE: exists=False length=0
WINDOW_TITLE=PC Emporium - Login
RESPONDING=True
APP_STOPPED
LOG_AFTER: exists=False length=0
NEW_LOG_ENTRIES: no
SMOKE_EXIT=0
```

---

## Rule 2 evidence (protected logic unchanged)

Command: `git diff --stat 6c0c700 HEAD -- migrations CreateDatabase.sql Services/SaleService.cs Services/PaymentService.cs Services/ProductService.cs Models`

```
(empty output)
```

`RULE2_END` — no changes in `migrations\`, `CreateDatabase.sql`, `Services\SaleService.cs`, `Services\PaymentService.cs`, `Services\ProductService.cs` or `Models\`.

Other protected-folder changes are limited to the files allowed by the task: `Services\AccountService.cs` (moved from root), `Services\DashboardService.cs` (`Load()` removed), `Services\StartupException.cs` (new), `Data\SchemaCheck.cs` (`StartupException`), `WinFormsApp2.Tests\AccountServiceTests.cs` (new), `WinFormsApp2.Tests\FreshSchemaTests.cs:34` (exception type assertion only).

---

## UNVERIFIED

Only the build, the 29 tests, the off-screen lifecycle harness A-G, the schema-guard and smoke-test output above were observed. Everything below was not run and is UNVERIFIED:

- Visual appearance and real mouse/keyboard clicks in any screen (no screenshots).
- Real click on the shell exit confirmation `MessageBox` (harness used the `ConfirmExitPrompt` seam) and real X-button clicks (harness called `Form.Close()`).
- Real click on Login/Register/Logout/Complete Sale/Add Product/Stock/Update Ledger buttons with a visible window and a person typing.
- ErrorProvider icon rendering and tooltips.
- Login into the shell on a completely empty `customer` table (blocked by the pre-existing `upledger` "No data found" modal; not fixed here).
- Debounce feel, wait cursor, cancellation in real typing; disposal of `CancellationTokenSource` in live UI use (only code + build/tests).
- Startup error dialogs for missing config / old schema (unit test covers `SchemaCheck` exception type and message only; `Program.Main` dialogs not clicked).
- Real database `AP_Project` migration (never connected to it).
- Performance with a large database.

---

## Follow-up: empty-state instead of modal on a fresh database

Commit: `fix: empty-state instead of modal on fresh database`.

- **upledger (fixed):** the modal `MessageBox.Show("No data found", ...)` in `LoadCustomers` is removed. `upledger.cs:12,14,29-37` creates an `EmptyState` overlay on `cardPayment.Body` with the text "No customers with credit yet. Customers appear here after their first sale." and icon `Users`. `upledger.cs:88-112` fills the customer list and calls `UpdateCustomerState()` (`:117-125`), which shows or hides the overlay and enables/disables the amount box (`textBox2`) and Save Payment (`iconButton1`). The save `finally` (`:179-183`) re-enables Save only when customers exist. Handler names, `PaymentService.RecordPayment`, validation, `ErrorProvider` and the DB-error dialog are unchanged. No `*.Designer.cs` edit.
- **Other screens checked for constructor-load modals on an empty database:**
  - `sell.cs:50,193-216`: loads product names into the combo box; no modal on an empty list (only an Error ID dialog in the DB-error catch). No change.
  - `stock.cs:40,74-89`: `LoadProducts` loads names into the combo box; no modal on an empty list. No change.
  - `addproduct.cs`: constructor does not query the database; no modal. No change.
  - `Invoice.cs:35`, `Ledger.cs:31`, `overall.cs:31`, `UserControl2.cs:33`: async loads already show the existing `EmptyState` overlays (`emptyStateInvoices`, `emptyStateLedger`, `emptyStateCustomers`, `emptyStateProducts`) when empty; no empty-database modal. No change.
  - **Found:** only `upledger` showed a modal on an empty database.
- **Verification (ran):** `dotnet build WinFormsApp2.sln -v minimal` -> `Build succeeded. 0 Warning(s) 0 Error(s)`; `dotnet test WinFormsApp2.Tests/WinFormsApp2.Tests.csproj --no-build -v minimal` -> `Passed! - Failed: 0, Passed: 29, Skipped: 0, Total: 29`; fresh-install schema test -> 1/1 passed. Temporary off-screen smoke harness (outside project, deleted) on `AP_Project_Test` with fresh schema and 0 customers (1 seeded account) printed:

```
PRECHECK customers=0 accounts=1
SMOKE START
AFTER_LOGIN shellVisible=True emptyStateVisible=True emptyText="No customers with credit yet. Customers appear here after their first sale." amountEnabled=False saveEnabled=False comboItems=0 customersInDb=0
AFTER_RELOAD emptyStateVisible=False amountEnabled=True saveEnabled=True comboItems=1 customersInDb=1
LOG: before=False after=False
SMOKE_DONE exit=True visibleForms=0 openForms=[]
SMOKE_EXIT=0
```

  The click on Sign in returned normally (a modal dialog would have blocked it and hit the 10 s watchdog). `logs\app.log` was absent before and after.
- **UNVERIFIED:** visual look of the overlay on the card (text wrapping, icon position), real mouse click on Reload/Sign in, and the real `.exe` window this time (login smoke ran through the off-screen harness; log check was the harness base-dir `logs\app.log`, and `bin\Debug\net8.0-windows\logs\app.log` was not created).
