# Audit fixes progress (NEW-001 to NEW-008)

Branch: `integrate/ui-phase1`. Local commits only. Never touch `AP_Project`, never open `appsettings.json`.

- [x] Step 0: read audit report, `design/INTEGRATION_RESULT.md`, `task.md`; re-checked each finding in code.
- [x] Step 1: NEW-001 single login form lifecycle + harness scenarios A-G (all 7 scenarios EXITED, visibleForms=0).
- [x] Step 2: NEW-002 saving guards; NEW-004 `Services\AccountService.cs` + transaction + `AccountServiceTests.cs` (29/29 tests pass).
- [x] Step 3: NEW-003 dead handlers; NEW-005 dispose CTS; NEW-006 remove `DashboardService.Load()`; NEW-007 `StartupException` (29/29 tests pass).
- [x] Step 4: NEW-008 documentation corrections + "Post-audit fixes" section.
- [ ] Step 5: final smoke test on `AP_Project_Test` (fresh schema, app start, log check).
- [ ] Final: `design/AUDIT_FIXES_RESULT.md` + rule 2 diff evidence + final build/tests.

## Step log

- Step 0: audit findings confirmed in `audit_report/10_INTEGRATION_AUDIT.md` (section 10).
- Step 1 (`fix: single login form lifecycle (NEW-001)`): new `UI/AppExit.cs` (one exit path, ignores transient `Toast`); `Form1.cs` no longer attaches `Form2.FormClosed -> Application.Exit`; `Form2.cs` shows existing `Form1.f` and closes itself on Back/Register success; `Form2_FormClosed` exits only when no other real form is visible; `Form3.cs` logout shows existing `Form1.f` (no `new Form1()`), exit prompt via `ConfirmExitPrompt` seam, `Form3_FormClosed` exits via `AppExit`; removed unwired `iconButton6_Click_1` (`Application.Exit`). Build 0 errors. Off-screen harness (temp, deleted) scenarios A-G all exited cleanly.
- Step 2 (`fix: saving guards and AccountService (NEW-002, NEW-004)`): `addproduct.cs`, `stock.cs`, `Form2.cs` register handler now have `_isSaving` + disabled primary button + `finally`; register catches `ValidationException` and shows its message. Root `AccountService.cs` moved to `Services\AccountService.cs` (`namespace WinFormsApp2.Services`, `public`), duplicate check + insert in one transaction, SQL 2601/2627 mapped to `ValidationException("Username already exists")`, unused `UsernameExists` removed. New `WinFormsApp2.Tests\AccountServiceTests.cs` (hash, duplicate, parallel race). Build 0 warnings/errors; tests 29/29 passed.
- Step 3 (`chore: remove dead handlers, dispose CTS, startup exception type (NEW-003, 005, 006, 007)`): removed dead handlers (`Form1.pictureBox2_Click`, `Form2.pictureBox2_Click`, `Form3.label1_Click`, `Form3.iconButton6_Click`, `Form3.iconButton7_Click`, `Form3.iconButton7_Click_1`, `Form3.stock1_Load`, `Form3.iconButton6_Click_2`, `Invoice.textBox1_TextChanged`, `UserControl2.iconButton2_Click`, `sell.dataGridView1_CellStateChanged`; `Form3.iconButton6_Click_1` removed in Step 1). CTS now cancels + disposes the previous source in all five screens, `Disposed` disposes the current one, `ObjectDisposedException` caught; stale guard unchanged. `DashboardService.Load()` removed. New `Services\StartupException.cs`; `Program.cs` and `Data\SchemaCheck.cs` use it; other startup exceptions get AppLog + Error ID. Updated `WinFormsApp2.Tests\FreshSchemaTests.cs:33` to `Assert.Throws<StartupException>` (xUnit exact-type check; StartupException derives from InvalidOperationException). Build 0 warnings/errors; tests 29/29 passed.
- Step 4 (`docs: correct integration result (NEW-008)`): `design\INTEGRATION_RESULT.md` corrected `PdfDialog` -> `PrintDialog` (`sell.cs:599-611`), tab-order refs (`Form1.cs:47-48`, `Form2.Designer.cs:269,296`), `UserControl1.cs` load/cancel/accessibility line refs, and added the "Post-audit fixes" table for NEW-001..NEW-008.
