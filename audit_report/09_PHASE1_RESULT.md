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
