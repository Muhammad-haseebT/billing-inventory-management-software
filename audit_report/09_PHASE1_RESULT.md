# 09_PHASE1_RESULT — WinFormsApp2 Phase 1

Branch: `fix/phase1` (local commits only, nothing pushed).
Rules followed: no access to `AP_Project`, `appsettings.json` not opened or printed,
connection strings/env values not printed, `recieved` column name unchanged.

## Environment notes

- SQL Server `MSSQLSERVER` is running on this PC. `AP_Project_Test` was missing, so it
  was created on `localhost` (empty database) for this work.
- `AP_TEST_CONNECTION` is **not** set as a User or Machine environment variable on this PC.
  Tests were run with `AP_TEST_CONNECTION` set only for the test process, using local
  Windows authentication and database `AP_Project_Test` (value not printed).
  `TestDb` refuses any database name other than `AP_Project_Test`.
- `dotnet` used: `%USERPROFILE%\.dotnet-sdk8\dotnet.exe` (SDK 8.0.428).
- GUI was **not** launched (it would connect to the real database). Every UI behaviour in
  this report is **UNVERIFIED** at runtime unless a test covers the service behind it.
- The UI redesign branch `ui/redesign` is separate. Its uncommitted design docs were
  committed there (`docs: record UI redesign progress and result`) before switching to
  `fix/phase1`. Nothing from `ui/redesign` was merged into `fix/phase1`.

---

## Session 1 — Safety, environment, migrations, test base

### Starting state found in the repo

- Baseline commit `89bb70a chore: baseline before phase 1 fixes` and a first partial
  Phase 1 commit `bc48881 fix: phase 1 money, stock and transaction safety` already existed.
- Already done in `bc48881`: `.gitignore` ignores `appsettings.json`,
  `appsettings.example.json` exists, services folder + decimal money in forms,
  BUG-008 fix, basic input validation, `Migrations/Phase1_CheckConstraints.sql`.
- Build of the starting state (`bc48881`): **Build succeeded. 0 Warning(s) 0 Error(s).**
  The build of the original baseline `89bb70a` itself was not recorded by the earlier pass.

### Files changed in Session 1

- `tests/old_schema.sql` (new): pre-Phase-1 schema from baseline `89bb70a` (tables only).
- `migrations/001_phase1.sql` (new): idempotent, `SET XACT_ABORT ON`, one transaction:
  `invoicedetail.cost` (NULL -> backfill from current `product.price` -> NOT NULL default 0,
  backfill noted as ESTIMATE), `payment` + `payment_allocation` tables,
  indexes `IX_invoice_customer_name`, `IX_invoice_date`, `IX_invoicedetail_cname`,
  `invoicedetail.discount` FLOAT -> DECIMAL(5,2) (drops/recreates default constraint,
  stops and rolls back if any value is outside 0..100), CHECK constraints WITH NOCHECK
  (`CK_product_qty`, `CK_invoicedetail_qty`, `CK_invoicedetail_discount`) with violating
  rows printed, `schema_version` table with version 1.
- `migrations/002_reconcile.sql` (new): dry run by default (`DECLARE @Apply BIT = 0`),
  prints BEFORE/AFTER values and MANUAL REVIEW list, one transaction rolled back when
  `@Apply = 0`, refuses a second run when `is_migrated = 1` payments exist.
- `migrations/Phase1_CheckConstraints.sql`: folder renamed `Migrations` -> `migrations`
  (file kept, superseded by 001 for full migrations).
- `CreateDatabase.sql`: fresh install now matches the final Phase 1 schema (discount
  DECIMAL(5,2), cost column, payment/payment_allocation/schema_version tables, indexes,
  checks). BUG-001: seeded plaintext `admin` row removed; comment says the first user
  registers in the app.
- `Models/InvoiceDetail.cs`: `Cost` decimal, `Discount` decimal(5,2).
- `Models/Payment.cs`, `Models/PaymentAllocation.cs` (new).
- `Models/Customer.cs`, `Models/Invoice.cs`: navigation properties added.
- `Data/AppDbContext.cs`: new entities mapped, indexes mapped, discount/cost mappings.
- `Data/AppDbContextFactory.cs`: `AddEnvironmentVariables()` after JSON, appsettings
  optional, walk-up to the folder containing appsettings.json (BUG-041).
- `Data/SchemaCheck.cs` (new): checks `schema_version` table and throws a clear message.
- `Program.cs`: configuration reads `appsettings.json` (optional) then
  `AddEnvironmentVariables()` (`ConnectionStrings__DefaultConnection` wins); startup
  refuses an old schema with "Run migrations\001_phase1.sql"; exits on failure.
- `Services/SaleService.cs`: `Discount` decimal, per-line `Cost` saved (minimal compile
  fix for Session 1; full Session 2 changes below).
- `WinFormsApp2.csproj`: `Microsoft.Extensions.Configuration.EnvironmentVariables` 8.0.0;
  `WinFormsApp2.Tests/**` excluded from compile/embedded resource/none/page items.
- `WinFormsApp2.Tests/` (new xUnit project, added to `WinFormsApp2.sln`):
  - `TestDb.cs`: reads `AP_TEST_CONNECTION`, refuses any database other than
    `AP_Project_Test`, drops tables and recreates the old schema, applies scripts,
    snapshots data rows.
  - `MigrationTests.cs`: 6 tests.
- `audit_report/09_PHASE1_RESULT.md` (this file).

### Verification (real output)

`dotnet build WinFormsApp2.sln -v minimal`:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

`dotnet test WinFormsApp2.Tests/WinFormsApp2.Tests.csproj --no-build -v minimal`:
```
Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6, Duration: 1 s - WinFormsApp2.Tests.dll (net8.0)
```
Tests: `Migration001_AddsSchema_BackfillsCost_AndIsIdempotent`,
`Migration001_StopsAndRollsBack_WhenDiscountOutsideRange`,
`Reconcile_DryRun_ChangesNothing`,
`Reconcile_Apply_FixesTotalsAndAllocatesOldestFirst`,
`Reconcile_SecondApply_RefusesAndChangesNothing`,
`Reconcile_ManualReviewCases_AreUntouched`.

### Session 1 open problems / notes

- `ConnectionStrings__DefaultConnection` override and the startup schema check are
  UNVERIFIED in the running GUI (no GUI launch; would require a configured database).
- `appsettings.json` is ignored (`git check-ignore appsettings.json` -> `.gitignore:365`)
  and is not tracked (`git ls-files` count 0).
- `002_reconcile.sql` recomputes `invoice.credit = sale - receive` for reconciled
  customers even when the sale total already matched the lines (keeps the invariant).
- MANUAL REVIEW is triggered for: negative `paid_later`, negative resulting credit,
  `paid_later` larger than outstanding (old header or corrected lines).
- CHECK constraints from 001 are added WITH NOCHECK (existing bad rows stay; new rows
  are checked). Fresh `CreateDatabase.sql` creates them as normal trusted checks.

---

## Session 2 — SaleService (sale + edit)

### Files changed in Session 2

- `Services/SaleService.cs`:
  - Create: one context + one Serializable transaction. Order: locked invoice id
    (`MAX(id)+1 WITH (UPDLOCK, HOLDLOCK)`), customer, invoice header (`invoice_path`
    NULL), lines with cost snapshot, `SaveChanges`, conditional stock update
    (`WHERE name=@name AND qty>=@n`), commit. Stock failure names the product,
    requested qty and available qty. `received` validated `0 <= received <= total`.
  - Edit: one context + one transaction. Customer name is locked (changing it is
    rejected). Restores old stock, replaces lines, recomputes totals with old line
    costs for existing products (new products use current cost), recomputes header
    `sale/purchase/profit/credit`, applies differences to customer
    sale/credit/recieved, deducts new stock with the same conditional update, commit.
    Blocks the edit when the new total is less than the already received amount, or
    when received is less than already received. `invoice_path` is not changed before
    commit.
  - New `SaveInvoicePath(invoiceId, path)`: one context + one transaction, called by
    the form only after the PDF file is generated.
- `sell.cs`:
  - `SetSaving` disables Sell, Save Edit, Add to cart, row buttons (`dataGridView1`),
    Load and customer name during a save; always re-enabled in `finally` (BUG-016).
  - PDF generation and `invoice_path` save happen only after commit. PDF/path failure
    shows "Sale saved, PDF failed." / "Invoice saved, PDF failed." and does not undo
    or repeat the sale. Error message box removed from `GenerateInvoice`.
  - Edit mode disables the customer name text box, loads received with 2 decimals,
    and an empty received box keeps the old received amount. Customer rename is also
    rejected in the service.
  - Loading a missing invoice shows "Invoice not found." and changes nothing else.
  - Discount read back as decimal (`d.Discount`); preview failure shows a message.
  - Literal `\n` save dialog text was already correct in `bc48881` (checked in code).
  - Product combo filter was already `Qty > 0` (from `bc48881`, checked in code).
- `WinFormsApp2.Tests/SaleServiceTests.cs` (new): 11 tests (a-h plus validation, extra
  cash, missing invoice and line-step failure).
- `audit_report/09_PHASE1_RESULT.md` (this section).

### Verification (real output)

`dotnet build WinFormsApp2.sln -v minimal`:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

`dotnet test WinFormsApp2.Tests/WinFormsApp2.Tests.csproj --no-build -v minimal`:
```
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 2 s - WinFormsApp2.Tests.dll (net8.0)
```

Tests added: `CreateSale_Normal_SavesStockHeaderLinesCustomer_AndPathAfterCommit`,
`CreateSale_LineInsertFailure_RollsBackEverything`,
`CreateSale_InsufficientStock_RejectedWithClearResult_NothingSaved`,
`CreateSale_TwoParallelSalesOfLastUnits_ExactlyOneSucceeds`,
`CreateSale_ParallelSales_UniqueInvoiceNumbersWithoutGaps`,
`UpdateSale_FiveToTwo_UpdatesStockHeaderAndCustomer`,
`UpdateSale_ExtraCash_IsAddedToReceived`,
`UpdateSale_BelowReceivedAmount_BlockedAndNothingChanged`,
`UpdateSale_ProductCostChange_DoesNotAlterOldInvoiceProfit`,
`UpdateSale_MissingInvoice_ThrowsInvoiceNotFound`,
`ServiceValidation_RejectsBadInput_AndSavesNothing`.

### Session 2 open problems / notes

- `sell.cs` PDF generation/print flow and button enabling in the real UI are
  **UNVERIFIED** (GUI not launched; the service behind it is tested).
- "Failure at lines step" is injected with a temporary SQL trigger in the test
  database (a real DB failure after customer/header save); rollback verified.
- Extra cash entered while editing updates invoice/customer receive directly; it does
  not write a `payment` row (not requested for Session 2). Note for review.
- The parallel sale tests rely on the Serializable transaction + UPDLOCK/HOLDLOCK;
  passed with 3 concurrent sales getting ids 1,2,3 and no gaps.
- Conflict note: `Services/PaymentService.cs` was not touched in Session 2.

---

## Session 3 — PaymentService, validation, logging, final report

### Files changed in Session 3

- `Services/PaymentService.cs`: one context + one Serializable transaction. Validates
  customer (null/empty) and `amount > 0`; outstanding = sum of the customer's unpaid
  invoice credits; rejects `amount > outstanding`. Allocates oldest first (`date`, then
  `id`), increases `invoice.receive`, reduces `invoice.credit`, writes one `payment` row
  (`is_migrated = 0`) with `payment_allocation` rows, sets
  `customer.credit = outstanding - amount` and `customer.recieved += amount`, commits.
- `Services/AppLog.cs` (new): writes full detail (timestamp, level, error id, context,
  exception) to `logs\app.log` next to the executable; `Error(context, ex)` returns an
  8-character error id. A logging failure goes to debugger output and never crashes.
- `upledger.cs`: rewired to `PaymentService` (`decimal.TryParse`, null check on
  selection, Save button disabled while saving via `_isSaving` + `finally`, generic
  error message + error id).
- `Ledger.cs`, `overall.cs`, `UserControl2.cs`: money totals in `decimal` (already
  converted in `bc48881`; checked no `double`; error dialogs updated).
- `Invoice.cs`: rows add `sale, purchase, profit, receive, credit` matching grid column
  order `sale, Purchase, profit` (BUG-008). Error dialogs updated. UI not viewed.
- `addproduct.cs`, `stock.cs`: TryParse + `qty >= 0` + prices `>= 0` were already in
  `bc48881` (checked); error dialogs now generic + error id.
- `Program.cs`, `Form1.cs`, `Form2.cs`, `sell.cs`, `Invoice.cs`, `Ledger.cs`,
  `overall.cs`, `UserControl2.cs`, `stock.cs`, `upledger.cs`: no raw `ex.Message` or
  stack trace in dialogs. Full detail goes to `logs\app.log`, dialog shows a generic
  message + `Error ID` (BUG-018). Only our own `ValidationException` messages and the
  controlled startup messages are shown directly.
- `.gitignore`: explicit `logs/` line added (already matched by `[Ll]ogs/`).
- Tests: `WinFormsApp2.Tests/PaymentServiceTests.cs` (5), `FreshSchemaTests.cs` (fresh
  install vs migrated schema, schema guard, AppLog), `ProductServiceTests.cs` (1),
  `TestDb.cs` (DropAllTables, ApplyFreshInstallScript, SchemaFingerprint), test csproj
  copies `CreateDatabase.sql` into the test output.
- `audit_report/09_PHASE1_RESULT.md` (this section).

### Final verification (real output)

`dotnet build WinFormsApp2.sln -v minimal`:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

`dotnet test WinFormsApp2.Tests/WinFormsApp2.Tests.csproj --no-build -v minimal`
(`AP_TEST_CONNECTION` set for the test process only, database `AP_Project_Test`):
```
Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 3 s - WinFormsApp2.Tests.dll (net8.0)
```

Tests: MigrationTests (6), SaleServiceTests (11), PaymentServiceTests (5),
FreshSchemaTests (2) + AppLogTests (1), ProductServiceTests (1) = 26.

The fresh-install test ran `CreateDatabase.sql` (without its `CREATE DATABASE` / `USE`
batches, against `AP_Project_Test`) and compared schema metadata (tables, columns,
types, nullability, indexes, checks, FKs, defaults) with old schema + `001_phase1.sql`:
identical. It also confirmed 0 accounts seeded and 3 sample products.

---

## BUG status (touched in Phase 1)

| BUG | Status | Evidence (path:line) |
|---|---|---|
| BUG-001 | Fixed | `CreateDatabase.sql:7,263` (plaintext admin seed removed; first user registers); test asserts 0 accounts after fresh install |
| BUG-002 | Fixed (code; rotate `sa` password manually) | `.gitignore:365`, `appsettings.example.json`, `Program.cs:47`, `Data/AppDbContextFactory.cs:27` |
| BUG-003 | Fixed | `Services/SaleService.cs:48` (one context + one transaction); line-failure and stock-failure rollback tests |
| BUG-004 | Fixed | `Services/SaleService.cs:306` (conditional stock update), `:323` (message with product/requested/available), `migrations/001_phase1.sql` (`CK_product_qty`), `sell.cs:96` (`Qty > 0`) |
| BUG-005 | Fixed | `Services/SaleService.cs:63,328` (`UPDLOCK, HOLDLOCK` inside transaction); parallel tests get unique ids 1,2,3 with no gaps |
| BUG-006 | Fixed | `Services/SaleService.cs:155` (header + customer totals recomputed on edit); edit 5->2 test |
| BUG-007 | Fixed | `Services/PaymentService.cs:24` (allocates to invoices, writes `payment` + `payment_allocation`); payment tests |
| BUG-008 | Fixed | `Invoice.cs:43-45,138-140` (sale, purchase, profit order); grid order matches `Invoice.Designer.cs:202-215`; UI not viewed |
| BUG-009 | Fixed | `Services/SaleService.cs:155` (restore/replace/deduct in one transaction) |
| BUG-010 | Not fixed | No roles/authorisation (Phase 2) |
| BUG-011 | Not fixed | Logout still creates a new `Form1` (`Form3.cs`) |
| BUG-012 | Fixed | `sell.cs:253-265,597-620,785-810`, `addproduct.cs:70-84`, `stock.cs:76-88`, `upledger.cs:106`, service validation |
| BUG-013 | Fixed | `Services/SaleService.cs` ValidateAndNormalize (0..100), `migrations/001_phase1.sql` (FLOAT -> DECIMAL(5,2)), `CreateDatabase.sql:149` |
| BUG-014 | Fixed | `Services/Money.cs`, `Ledger.cs:75-84`, `overall.cs:38-47`, `UserControl2.cs:118-126`, `sell.cs` decimal fields |
| BUG-015 | Fixed | `Services/SaleService.cs:273` (`SaveInvoicePath`), `sell.cs:435-450` (PDF and path only after commit) |
| BUG-016 | Fixed | `sell.cs:335` (`SetSaving`), guards at `sell.cs:408,744,773,889`, `finally` blocks |
| BUG-017 | Fixed | `Services/PaymentService.cs:24`, `upledger.cs:113-138` |
| BUG-018 | Fixed | `Services/AppLog.cs:18`, `Program.cs:18-75`, catches in `Form1`, `Form2`, `sell`, `addproduct`, `stock`, `Invoice`, `Ledger`, `overall`, `UserControl2`, `upledger` show generic + Error ID |
| BUG-019 | Not fixed | Preview tooltip / F9 shortcut (outside Phase 1 pack) |
| BUG-020 | Not fixed | `Form3_FormClosing` / `Form2_FormClosing` still not subscribed |
| BUG-021 | Not fixed | No date-range filters |
| BUG-022 | Not fixed | Query per keystroke remains |
| BUG-023 | Not fixed | No return / credit-note flow |
| BUG-024 | Not fixed in code | No backup automation; manual backup steps below |
| BUG-025 | Not fixed | No login lockout; login error is now generic + Error ID |
| BUG-026 | Fixed | `Services/SaleService.cs:67-72,189-197`, `sell.cs` TryReadReceived (0 <= received <= total) |
| BUG-027 | Not fixed | Duplicate same-day invoice policy unchanged |
| BUG-028 | Fixed | `sell.cs:840-847` ("Invoice not found.", no state change) |
| BUG-029 | Not fixed | Dead screens `dashboard.*`, `UserControl3.*` still present |
| BUG-030 | Not fixed | Dead buttons (`overall`, `UserControl2`) |
| BUG-031 | Not fixed | Products grid headers (Phase 3 item 3.5) |
| BUG-032 | Not fixed | Ghost `ledger1` in `UserControl2.Designer.cs` |
| BUG-033 | Fixed | `sell.cs:926` (literal `\n\n` verified correct; already fixed in `bc48881`; UI not viewed) |
| BUG-034 | Fixed | `sell.cs:96` (`Qty > 0`; already in `bc48881`, verified) |
| BUG-035 | Not fixed | Add Product retail label (Phase 3) |
| BUG-036 | Not fixed | Unused print components |
| BUG-037 | Not fixed | Duplicate TabIndex in `Form3` |
| BUG-038 | Not fixed | Static `Form1.f` username source |
| BUG-039 | Not fixed | Composite PK `(invoiceid, Pname)` unchanged; service rejects duplicate product lines with a clear validation message |
| BUG-040 | Not fixed | Company details hardcoded in PDF |
| BUG-041 | Fixed | `Data/AppDbContextFactory.cs:17-30` (walk-up + env var override) |

No BUG ID was found to be "not a bug" in this pass. Audit note C5 (EF Restrict vs SQL
NO ACTION) is behaviourally equivalent, as the audit itself noted.

---

## Manual UI test steps (not run here — UNVERIFIED)

Run with a database that has `001_phase1.sql` applied and the real connection string in
`ConnectionStrings__DefaultConnection` (or local ignored `appsettings.json`).

1. **Login screen + DB check**: stop SQL Server, start the app -> dialog "Cannot connect
   to database... Error ID: X"; `logs\app.log` contains the detail. Start SQL Server,
   start the app -> login screen shows.
2. **Old schema guard**: start against a database without `schema_version` -> message
   "Run migrations\001_phase1.sql against the database..." and the app exits.
3. **Register / login**: click "Create an account", register a user -> login works
   (no seeded admin on a fresh install).
4. **Normal sale**: Sell -> choose product (combo lists only Qty > 0), enter Quantity 2,
   Discount 10, Received <= Total -> Complete Sale -> "Sale recorded successfully", PDF
   in `Documents\Invoices\<id>.pdf`, stock reduced by 2, Orders shows the new invoice,
   invoice path is saved.
5. **Insufficient stock**: Sell more than available -> "Not enough stock for '<name>'.
   Requested: n, available: m." Nothing is saved; stock unchanged.
6. **Double-click Sell**: buttons and grid are disabled while saving -> only one invoice
   is created.
7. **Edit invoice**: enter an existing id in "by inv id", click Load -> customer name
   box is disabled, grid fills, Save Changes enabled. Change 5 units to 2, Save Changes
   -> invoice header, customer totals, stock (restore 5, deduct 2) and PDF update.
8. **Edit below received**: invoice total 1000, received 600; edit lines to total 500,
   Save -> blocked with "New invoice total (500.00) is less than the amount already
   received (600.00)."; nothing changes.
9. **Missing invoice**: type 999999 and Load -> "Invoice not found.", screen unchanged.
10. **Payment**: Update Ledger -> select customer with 1000 outstanding, enter 400 ->
    Save Payment. Save button is disabled while saving. Then Ledger shows invoice
    receive 400 / credit 600; Customer Ledger shows credit 600; the two total credit
    figures are equal.
11. **Payment spanning invoices**: customer with older invoice 1000 and newer invoice
    500; pay 1200 -> older invoice credit 0 / receive 1000, newer receive 200 / credit
    300.
12. **Payment validation**: enter 0, a negative number, text, or more than outstanding
    -> validation message; nothing changes.
13. **Orders columns**: invoice with sale 1000, purchase 600, profit 400 -> Purchase
    column shows 600, profit column shows 400.
14. **Products / Add Product / Stock**: type `abc`, `-5`, or `150` discount in the
    relevant fields -> validation message, nothing saved. Duplicate product name ->
    validation message.
15. **Error dialog**: trigger any unexpected failure -> dialog shows a generic message +
    "Error ID: XXXXXXXX"; `logs\app.log` has the stack trace under that id. No stack
    trace or raw DB text in the dialog.
16. **After-sale state**: after Complete Sale / Save Changes / a failed save, Sell and
    row buttons are enabled again; customer name box is enabled again in normal mode.

---

## Exact steps: back up and migrate the REAL database (`AP_Project`)

Do this with the app closed. Never paste the real `sa` password into a script, chat or
command history; use SSMS's login dialog or Windows authentication.

1. **Backup**
   - Zip the project folder as a second safety copy.
   - SSMS: right-click `AP_Project` -> Tasks -> Back Up... -> Full, destination
     `D:\Backups\AP_Project_before_phase1.bak`, check "Verify backup when finished" -> OK.
   - Or sqlcmd (Windows auth, adjust server/path):
     ```
     sqlcmd -S localhost -E -C -b -Q "BACKUP DATABASE [AP_Project] TO DISK = N'D:\Backups\AP_Project_before_phase1.bak' WITH COPY_ONLY, INIT, CHECKSUM, STATS = 10;"
     sqlcmd -S localhost -E -C -b -Q "RESTORE VERIFYONLY FROM DISK = N'D:\Backups\AP_Project_before_phase1.bak' WITH CHECKSUM;"
     ```
2. **Apply 001 (schema only)**
   - SSMS: open `migrations\001_phase1.sql`, select database `AP_Project` in the
     database dropdown, Execute. Expected final message:
     `001_phase1.sql applied successfully.`
   - Or: `sqlcmd -S localhost -E -C -b -f 65001 -d AP_Project -i "migrations\001_phase1.sql"`
   - Check: `SELECT * FROM dbo.schema_version;` must show version 1.
   - If `discount` has values outside 0..100, the script prints those rows, raises an
     error and rolls back everything. Fix those rows, then run it again. The script is
     idempotent and can be re-run safely.
   - Review the printed rows for negative `product.qty` / non-positive
     `invoicedetail.Qty` (the checks are added WITH NOCHECK, so old bad rows stay).
3. **Dry run 002 (default `@Apply = 0`)**
   - SSMS: open `migrations\002_reconcile.sql` (database `AP_Project`), Execute.
   - Or: `sqlcmd -S localhost -E -C -b -f 65001 -d AP_Project -i "migrations\002_reconcile.sql"`
   - Expected final message: `DRY RUN: @Apply = 0, all changes rolled back.` Nothing is
     committed.
   - Keep the output: `BEFORE`/`AFTER` per customer and invoice, the `MANUAL REVIEW`
     list, and the migrated payments. If `MANUAL REVIEW` has rows, review them by hand.
4. **Apply 002**
   - Make a copy of the script with the flag changed (edit in SSMS or PowerShell):
     ```
     (Get-Content "migrations\002_reconcile.sql") -replace 'DECLARE @Apply BIT = 0;','DECLARE @Apply BIT = 1;' | Set-Content "migrations\002_reconcile_apply.sql"
     ```
     Run `migrations\002_reconcile_apply.sql` against `AP_Project` (SSMS or sqlcmd).
     Expected: `APPLIED: reconciliation committed.` Then delete the temporary
     `002_reconcile_apply.sql` file.
   - Running 002 again refuses with "Reconciliation was already applied...".
   - Check: `MANUAL REVIEW` customers are unchanged; corrected customers have
     `customer.credit = SUM(invoice.credit)` and
     `customer.recieved = SUM(invoice.receive)`.
5. **Start the app**
   - Set the User environment variable `ConnectionStrings__DefaultConnection` to the
     real `AP_Project` connection string (or put it in the local ignored
     `appsettings.json`). Close and reopen the terminal/app launcher.
   - Start the app. It checks `schema_version` and exits with the migration message if
     the database is still old.
   - Log in with an existing account (or Register if none exists). Run the manual UI
     steps above.
6. **After migration**
   - Keep the `.bak` file until the shop has used the new version for a while.
   - For any `MANUAL REVIEW` customer, decide the correction by hand (e.g. find the
     missing/extra payment) before relying on the ledgers.

---

## Open problems

- **GUI was not launched.** All UI steps above are UNVERIFIED at runtime; the services
  behind them are covered by 26 passing tests.
- `AP_TEST_CONNECTION` is not set as a User/Machine env var on this PC. Tests were run
  with it set for the test process only (Windows auth, `AP_Project_Test`). Set the env
  var before running `dotnet test` yourself. `AP_Project_Test` was created on `localhost`.
- Baseline `89bb70a` build output was not recorded before changes; the starting build
  (`bc48881`) was 0 warnings / 0 errors.
- `001_phase1.sql` backfilled `invoicedetail.cost` from current `product.price`; those
  costs are estimates for old invoices, so old profits are approximate until edited.
- On upgraded databases the three CHECK constraints from 001 are WITH NOCHECK
  (untrusted); a fresh `CreateDatabase.sql` install has trusted checks. New/updated
  rows are validated in both cases.
- `002_reconcile.sql` MANUAL REVIEW customers are left untouched by design and need a
  human decision.
- Extra cash entered while editing an invoice updates invoice/customer receive directly;
  it does not create a `payment` row / allocation. Flag for review.
- The dry run of 002 advances the `payment` identity seed (identity values are not
  rolled back); no data rows are changed.
- `logs\app.log` has no rotation; it grows until cleaned manually (folder is gitignored).
- Parallel create-sale is tested; parallel edit/payment rely on the Serializable
  transaction and are not separately stress-tested.
- `ui/redesign` branch (new UI) was branched from the partial `fix/phase1` and is now
  behind these commits; merge/rebase it later to get the new UI plus these fixes. Its
  design docs were committed on `ui/redesign` and nothing was merged into `fix/phase1`.
- `migrations/Phase1_CheckConstraints.sql` is kept for history; `001_phase1.sql` now
  covers all Phase 1 schema changes.
- Phase 2/3 bugs listed as "Not fixed" in the BUG table remain open.
