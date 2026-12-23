# Integration result: ui/redesign + fix/phase1

Branch: `integrate/ui-phase1` (local commits only, nothing pushed).
Base: `fix/phase1` at `94eb6f6`.

| Commit | Message |
|---|---|
| `75aa11f` | `merge: ui/redesign into fix/phase1` |
| `78e2fd8` | `fix: async read-only screens, inline validation, accessibility and step 4 UI bugs` |
| `9831550` | `docs: integration result, step 3 and step 4 changes` |
| `6c0c700` | `docs: add task.md checkpoint and close integration progress` |

## Post-audit fixes

Fixes for the audit findings in `audit_report/10_INTEGRATION_AUDIT.md` (details in
`design/AUDIT_FIXES_RESULT.md`, progress in `design/AUDIT_FIXES_PROGRESS.md`):

| NEW ID | Commit | Summary |
|---|---|---|
| NEW-001 | `12b72fb` | Single login form for the whole app lifetime; one exit path (`UI/AppExit.cs`) |
| NEW-002 | `f2a2010` | `_isSaving` guard + disabled primary button + `finally` for Add Product, Stock and Register |
| NEW-004 | `f2a2010` | `AccountService` moved to `Services\AccountService.cs`; duplicate check + insert in one transaction; SQL 2601/2627 mapped to `ValidationException`; new `AccountServiceTests` |
| NEW-003 | `157dd44` | Dead/unwired handlers removed (including the unwired `Application.Exit()` duplicate) |
| NEW-005 | `157dd44` | Previous `CancellationTokenSource` cancelled and disposed; current one disposed with the control |
| NEW-006 | `157dd44` | Unused `DashboardService.Load()` removed |
| NEW-007 | `157dd44` | `Services\StartupException.cs`; `Program.cs` and `SchemaCheck.cs` use it; other startup errors get Error ID |
| NEW-008 | this commit | Corrected `PrintDialog` wording and line references (below) |

Line numbers elsewhere in this report describe commit `6c0c700`. The corrected rows below use the
current line numbers after the post-audit fixes.

Rule checks followed: nothing was run against `AP_Project`; `appsettings.json` was not opened or printed;
no connection string, password or env value was printed. `AP_TEST_CONNECTION` was set for the test and
harness processes only (database `AP_Project_Test`, local Windows auth).

---

## Step 1: Merge and conflict resolution

`git checkout -b integrate/ui-phase1` from `fix/phase1`, then `git merge ui/redesign`.
Seven files conflicted. All were resolved by keeping both sides where possible.

| File | Conflict | Resolution |
|---|---|---|
| `Form1.cs` | `using` block only (`Services` vs `UI`) | kept `Data`, `Services`, `UI`, `UI.Controls`, `EntityFrameworkCore` |
| `Form2.cs` | `using` block only | kept `Services` + `UI` + `UI.Controls` |
| `Invoice.cs` | `using` block only | kept `Services` + `UI` + `UI.Controls` |
| `Ledger.cs` | `using` block only | kept `Services` + `UI` + `UI.Controls` |
| `overall.cs` | `using` block only | kept `Services` + `UI` + `UI.Controls` |
| `UserControl2.cs` | `using` block only | kept `Services` + `UI` + `UI.Controls` |
| `sell.cs` | 2 hunks: `ResetAfterSale()` (Phase 1) vs inline UI reset (redesign) | kept `ResetAfterSale()` in both places; moved the redesign's `panelEditBanner.Visible = false;` into `ResetAfterSale()` so the edit banner still hides after a sale/save |

Auto-merged files were checked by reading them: `sell.cs` kept `SaleService`, `SetSaving`/`_isSaving` with
`finally`, `TryParse` checks, `Qty > 0` combo filter, `Money.Round`, generic `Error ID` dialogs, edit-mode
customer lock, `"Invoice not found."`, `TriggerCompleteSale()`, and the redesign layout/styles/empty states.
`upledger.cs` kept `PaymentService` + `_isSaving` + disabled Save button + `finally`.
`addproduct.cs`/`stock.cs` kept `ProductService` + validation. `Form3.cs` kept the redesign shell/nav/clocks.

Extra change in Step 1 (regression grep): `Form2.cs` wrote the new account directly (`ctx.Accounts.Add` +
`ctx.SaveChanges`). Moved into `AccountService.cs` (new root helper, outside the protected folders);
`Form2.cs:116` now calls `AccountService.Register(...)`. Behaviour is the same (duplicate check, BCrypt hash,
save). Forms no longer call `SaveChanges`.

Build after merge and after the fixes (real output, `dotnet build WinFormsApp2.sln -v minimal`):
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

Tests (real output, `AP_TEST_CONNECTION` for the test process only, database `AP_Project_Test`):
```
Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 3 s - WinFormsApp2.Tests.dll (net8.0)
```

### Regression greps (after the merge and after the Step 3/4 changes)

- `ex.Message` / `ex.ToString()` / `StackTrace`:
  - `addproduct.cs:140`, `sell.cs:570`, `sell.cs:1066`, `stock.cs:132`, `upledger.cs:146` are inside
    `catch (ValidationException ex)` and show only our own validation messages.
  - `Program.cs:66` shows `InvalidOperationException.Message` for controlled startup messages
    (missing config / old schema); unexpected exceptions use `AppLog` + `Error ID` (`Program.cs:68-76`).
  - `Services/AppLog.cs:38` writes full detail to `logs\app.log` only.
  - No raw exception text or stack trace in any dialog.
- `double` / `float`: only GDI drawing in `UI/Controls/BarChart.cs:71-84` and
  `UI/Controls/GradientPanel.cs:12`. No money uses `double`/`float` (all `decimal`).
- `SaveChanges` / `ExecuteSql` outside `Services\`: only `AccountService.cs:33` (new helper). No form writes.
- Designer event handlers: every `Click`, `TextChanged`, `SelectedIndexChanged`, `Load`, `KeyDown`,
  `KeyUp`, `FormClosed`, `Enter` subscription in `*.Designer.cs` has a matching method.
  (`label9_Click` lives inside `sell.Designer.cs:26` itself and is wired at `sell.Designer.cs:881`.)
- `.ToList()` in the five read-only screens: only `tableLowStock.Controls.Cast<Control>().ToList()`
  (`UserControl1.cs:161`, UI controls, not a query).

### Rule 4 evidence

`git diff --stat fix/phase1 HEAD -- Services Data Models migrations WinFormsApp2.Tests` (run at the end):
```
 Services/DashboardService.cs | 193 +++++++++++++++++++++++++++++++++++++++++++
 1 file changed, 193 insertions(+)
```
Only the new `Services/DashboardService.cs` differs. Nothing in `Data\`, `Models\`, `migrations\`,
`CreateDatabase.sql` or `WinFormsApp2.Tests\` changed. `DashboardService.cs` is still read-only
(one context per call, `AsNoTracking`, no writes/transactions); it gained `LoadAsync(CancellationToken)`
using `ToListAsync` for Step 3 and `Load()` now calls it (`Services/DashboardService.cs:55-61`).

---

## Step 2: GUI smoke test against `AP_Project_Test` only

1. Fresh schema in `AP_Project_Test`: ran the existing test
   `FreshSchemaTests.FreshInstall_MatchesMigratedSchema_AndSeedsNoAccount` with `AP_TEST_CONNECTION`
   (it runs `CreateDatabase.sql` without `CREATE DATABASE`/`USE` through `TestDb`). Passed.
2. Started `bin\Debug\net8.0-windows\WinFormsApp2.exe` with a process-scoped
   `ConnectionStrings__DefaultConnection` pointing at `AP_Project_Test` (a guard aborts if it contains
   `Database=AP_Project;`) and `DOTNET_ROOT` pointing at the local .NET 8 SDK folder (the machine only has
   .NET 9 globally installed, so the first launch attempt without `DOTNET_ROOT` failed to start; this is an
   environment note, not an app error).
3. After 10 seconds (real output from `Get-Process`):
```
Id               : 9940
MainWindowTitle  : PC Emporium - Login
Responding       : True
MainWindowHandle : 921086
```
   `logs\app.log` was not created (no new errors). The app was then stopped.

### Extra runtime harness (temporary, outside the project, deleted after use)

A throwaway console/WinForms harness in the system temp folder referenced the built project, ran against
`AP_Project_Test` with `SchemaCheck.EnsureSchemaVersion()`, and showed each screen off-screen. Real output:
```
LOGIN: err='Username is required.' container=True pw=err='Password is required.' container=True
REGISTER: err='Username is required.' container=True pw=err='' container=True
DASHBOARD: errorVisible=False recentRows=0
PRODUCTS: rows=3 searchEnabled=True
INVOICES: rows=0 searchEnabled=True
LEDGER: rows=0 searchEnabled=True
CUSTOMERLEDGER: rows=0 searchEnabled=True
ADDPRODUCT: err='Product Name is required.' container=True
STOCK: err='Quantity must be a whole number of 0 or more.' container=True
UPLEDGER: err='' container=True cust=err='Please select a customer.' container=True
SELL: err='Please enter the customer's name.' container=True
ESC_CLEAR: qty= price= disc=0
FORM3: title=PC Emporium — Inventory & Billing visible=True
HARNESS_DONE
```
(REGISTER stops at the first missing field, so the password error is empty; UPLEDGER stops at the missing
customer, so the amount error is empty. No message boxes appeared and no unhandled exceptions occurred.)

---

## Step 3: WinForms best practices

### Designer safety

New styling/validation/accessibility is in the `.cs` partials (`ApplyDesign()` called after
`InitializeComponent()`; new helper `UI/ValidationUi.cs`). No `*.Designer.cs` was edited for Step 3.
One exception in Step 4: `sell.Designer.cs` and `sell.resx` had dead components removed for BUG-036
(no layout change, see below).

### Inline validation (`ErrorProvider`)

`UI/ValidationUi.cs` creates a steady `ErrorProvider` attached to the host form (`CreateProvider`) and
clears a field's error as soon as it is edited (`ClearOnEdit` / `ClearOnSelect`). Field rules are unchanged;
only the presentation changed from per-field `MessageBox` to the red icon + tooltip. Service
`ValidationException` dialogs and generic `Error ID` dialogs are unchanged.

| Screen | Provider setup | Inline checks now shown on the field |
|---|---|---|
| Login | `Form1.cs:12,28-32` | username/password required: `Form1.cs:94-103` (textBox12Host / textBox2Host) |
| Register | `Form2.cs:14,26-30` | required, username letters, password rule: `Form2.cs:88-112` |
| Add Product | `addproduct.cs:19-24` | required + range checks: `addproduct.cs:84-123` (hosts 1-4) |
| Stock | `stock.cs:18-23` | product required, qty/cost/retail: `stock.cs:100-121` |
| Update Ledger | `upledger.cs:22-25` | customer required, amount required/number: `upledger.cs:111-131` |
| Sell | `sell.cs:82-90,163,404-431` | customer name `:522`, received `:407-428`, add to cart `:691-745`, save row `:905-928`, invoice id `:956,1021,1125`. Cart grid row errors stay as dialogs (`TryReadCart`) |

### Async loading (read-only screens only)

`DashboardService.LoadAsync` (`Services/DashboardService.cs:61-193`, `ToListAsync` at 75, 85, 95, 122, 140, 160)
and the screens below. Each load: `Cursor = Cursors.WaitCursor` + `UseWaitCursor = true`; search box disabled;
`ToListAsync(token)`; stale results ignored (`_loadVersion` + `token.IsCancellationRequested`); `finally`
restores cursor and search box only for the latest load; cancellable 300 ms debounce via
`CancellationTokenSource` (`ScheduleLoad` / `DebouncedLoadAsync`). No write path became async.

| Screen | File | Key lines |
|---|---|---|
| Dashboard | `UserControl1.cs` | load `:81-164` (`DashboardService.LoadAsync` `:98`, WaitCursor `:93-94`, cancel/dispose/version `:84-90`, restore `:156-162`); no search box exists on this screen |
| Products | `UserControl2.cs` | debounce `:73-91`, load `:98-155` (WaitCursor `:102-103`, disable `:104`, `ToListAsync` `:117`, stale `:119`, finally `:149-154`); totals now computed from the same rows (removed the extra sync query) |
| Invoices | `Invoice.cs` | debounce `:84-103`, load `:110-171` (WaitCursor `:114-115`, disable `:116`, `ToListAsync` `:128`, finally `:166-170`); search `:228`, refresh `:233` |
| Ledger | `Ledger.cs` | debounce `:75-89`, load `:96-161` (WaitCursor `:100-101`, disable `:102`, `ToListAsync` `:122`, finally `:158-160`); clear/refresh `:178-183` |
| Customer Ledger | `overall.cs` | debounce `:70-88`, load `:98-153` (WaitCursor `:100-101`, disable `:102`, `ToListAsync` `:115`, finally `:152`); reload `:160-163` |

`UserControl1.NotifyShown` and the dashboard `Load`/`OnVisibleChanged` handlers start the async load; a
newer load cancels and disposes the older source (`UserControl1.cs:84-89`).

### Accessibility basics

- `AccessibleName` on inputs and buttons, set in `ApplyDesign()`: `Form1.cs:40`, `Form2.cs:38`, `Form3.cs:54`,
  `addproduct.cs:42`, `stock.cs:46`, `upledger.cs:50`, `sell.cs:95`, `UserControl1.cs:31`,
  `UserControl2.cs:35`, `Invoice.cs:37`, `Ledger.cs:33`, `overall.cs:33`.
- Tab order follows visual order: `addproduct.cs:50-56` (name, purchase, retail, quantity, Add, Clear),
  `stock.cs:54-60`, `upledger.cs:59-65` (customer, reload, amount, Save); Login/Register buttons
  `Form1.cs:47-48` / `Form2.Designer.cs:269,296`; Sell inputs were already sequential 1..16 and read-only
  `textBox5/6/8` have `TabStop = false` (`sell.Designer.cs:519,602,902`).
- Shortcuts: Ctrl+1..9 navigation already existed in `Form3.cs:225-238` (key preview set in designer);
  F9 Complete Sale `Form3.cs:240-247`; Esc clears the cart input row: `Form3.cs:248-255` calls
  `sell1.ClearInputRow()` (`sell.cs:125-137`), and `SellInput_KeyDown` (`sell.cs:143-156`) also handles Esc in
  the quantity/price/discount boxes.
- No MVP/MVVM/DI introduced.

---

## Step 4: Remaining cheap UI bugs

| BUG | Status | Evidence / change |
|---|---|---|
| BUG-011 logout hidden main form | Fixed (code) | `Form3.cs:15,296-307`: logout sets `_loggingOut`, shows the existing `Form1.f` (creating one only if null/disposed), then closes the shell. `Form1.cs` login no longer attaches `form3.FormClosed += Application.Exit` (removed), and clears the password box; `Form3.cs:181` skips the exit prompt while `_loggingOut`. Closing the shell with X still asks and exits (`Form3.cs:179-197`). |
| BUG-020 FormClosing not subscribed | Fixed (code) | `Form3.cs:39` subscribes `this.FormClosing += Form3_FormClosing;` (confirm dialog on the shell only). `Form2_FormClosing` removed from `Form2.cs` (register window no longer has its own confirm). |
| BUG-029 dead screens | Already fixed by `ui/redesign` | `dashboard.*` and `UserControl3.*` deleted in the merge (6 files); grep finds no references; build passes. |
| BUG-030 dead Search buttons | Already fixed by `ui/redesign` | Old search buttons are hidden: `UserControl2.Designer.cs:173` (`iconButton1.Visible = false`), `overall.Designer.cs:172` (`iconButton1.Visible = false`); refresh buttons are wired (`UserControl2.Designer.cs:190`, `overall.Designer.cs:187`). No visible dead Search button remains. (Old empty handlers stay for the hidden controls.) |
| BUG-031 Products grid headers | Already fixed by `ui/redesign` | `UserControl2.Designer.cs:342-375`: `ID`, `NAME`, `QTY`, `RETAIL`, `COST` (hidden `:369`), blank hidden `:375`. Match the values added in `UserControl2.cs` (`id, name, qty, retail`). |
| BUG-032 ghost `ledger1` in Products | Already fixed by `ui/redesign` | No `ledger1`/ghost field in `UserControl2.Designer.cs`. |
| BUG-035 Add Product retail label | Already fixed by `ui/redesign` | `addproduct.Designer.cs:168-178`: `label5.Text = "Retail Price"` above the retail input (`tableLayoutPanel1.Controls.Add(label5, 1, 4)`). |
| BUG-036 unused print components | Fixed | Removed `printDocument1`, `printPreviewDialog1` and the unused `ComponentResourceManager` from `sell.Designer.cs` (14 lines: instantiation, configuration, declarations) and their 30 resx lines from `sell.resx` (tray locations, icon data). Printing still uses `PrintDialog` + `PdfiumViewer` (`sell.cs:599-611`). |
| BUG-037 duplicate TabIndex in shell | Already fixed by `ui/redesign` | `Form3.Designer.cs` nav buttons now use `TabIndex` 1..10 in visual order (Dashboard 1, Sell 2, Invoices 3, Products 4, Add Product 5, Stock 6, Ledger 7, Customer Ledger 8, Update Ledger 9, Logout 10). |

Other Step 3 bug references: BUG-019 F9 shortcut now exists (`Form3.cs:240-247`, `sell.cs:117-120`);
BUG-022 (query per keystroke) addressed by debounce + async + single load (above).

---

## UNVERIFIED

Everything below was **not** exercised at runtime and is UNVERIFIED. Only build, the 26 tests, the app
startup (login window), and the off-screen harness results above were actually observed.

- Visual appearance of any screen (layout, colors, spacing, fonts, rounding, empty-state overlays, chart).
- The ErrorProvider red icon rendering and tooltip position next to each field (the harness confirmed the
  error text is set on the right control and the provider is attached, not how it is drawn).
- Actual mouse/keyboard interaction: typing, clicking buttons, focus changes, tab traversal order, Ctrl+1..9,
  F9, Esc from every focus location (harness only called `ClearInputRow()` directly).
- Search debounce feel and the wait cursor; disabling/enabling the search box during real loads.
- Real save flows (CreateSale, UpdateSale, RecordPayment, AddProduct, UpdateProduct) through the UI with the
  new validation presentation; only service-level tests cover the services.
- Logout click (BUG-011) and the shell close-confirmation prompt (BUG-020): verified by reading the flow and
  the harness only constructed/shown Form3; neither button was clicked.
- FormClosing behaviour of Form2 / Form1.
- Register with valid data, login with valid credentials, and dashboard after a real login.
- `Ctrl+1..9` after logout/relogin cycles and the username label in the shell/status bar.
- The real database (`AP_Project`) migration: not run, nothing was connected to `AP_Project`.
- Performance with a large database (BUG-022 improvement not measured).

---

## Manual click-through (against a test database or after the real migration)

1. Start the app with the schema migrated (`001_phase1.sql`). The login window opens; `logs\app.log` has no
   new entries.
2. On Login, click Sign in with both fields empty -> red icons appear on Username and Password (no dialog).
   Type in the username -> its icon clears.
3. Click "Create an account". Click Create account empty -> red icon on Username. Enter `abc1` -> username
   error. Enter `abc` and password `abc123` -> password error. Type a valid password -> icons clear.
4. Register a valid user -> login screen shows "Register successfully". Sign in with that user -> shell opens
   on Dashboard with the greeting, date, KPI cards, 7-day chart and low-stock list.
5. Dashboard: click Refresh (top-right of the sales chart). Cursor shows wait; values reload; no error label.
6. Products: type a product name quickly in search -> results update after ~300 ms; search box is disabled
   during load and enabled again; totals match the filtered rows. Grid headers show ID, NAME, QTY, RETAIL.
7. Invoices: search a customer name, clear it, click Refresh -> list reloads and search re-enables. Open a PDF
   if an invoice exists.
8. Ledger: type a customer name -> totals update after debounce; click the refresh/search icon -> search
   clears and the full list returns. Customer Ledger: same test with its search box and reload button.
9. Sell: leave Customer Name empty and click Complete Sale -> red icon on Customer Name. Press Esc in the
   quantity/price/discount boxes -> inputs clear and discount returns to 0.
10. Sell: add an item (Enter in Quantity/Price/Discount adds to cart), add another, press F9 -> complete sale
    behaves the same as clicking the button. Try quantity greater than stock -> inline error on Quantity.
11. Sell edit mode: enter an invoice id, click Load -> customer name disabled, edit banner shown. Save Changes
    -> banner hides and fields reset. Load a missing id -> "Invoice not found.".
12. Add Product: empty name, negative quantity or price -> red icons on the matching fields. Fill valid
    values -> product added toast, fields cleared. Check the "Retail Price" label sits above the right field.
13. Stock: select a product, set quantity to `abc` -> red icon on Quantity. Update valid values -> toast.
14. Update Ledger: empty amount or non-numeric amount -> red icon on Amount; select a customer with credit
    and save a valid payment -> toast, credit label refreshes. Closing browser/window: click X on the shell
    -> exit confirmation appears (Yes exits, No stays).
15. Logout: click Logout -> login window appears (username kept, password empty), the shell is gone; sign in
    again -> one shell only, no duplicate window; close the login window -> process exits.
