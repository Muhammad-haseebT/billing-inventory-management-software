# Integration progress: ui/redesign + fix/phase1

Branch: `integrate/ui-phase1` (created from `fix/phase1`, merged `ui/redesign`).
Update this file after every step.

## Step 1: Integrate
- [x] Working tree clean on `fix/phase1`; created `integrate/ui-phase1`
- [x] `git merge ui/redesign` (conflicts in Form1.cs, Form2.cs, Invoice.cs, Ledger.cs, overall.cs, UserControl2.cs, sell.cs)
- [x] Resolve conflicts (keep Phase 1 logic + redesign layout/styling)
- [x] `dotnet build WinFormsApp2.sln` -> 0 errors
- [x] `dotnet test` -> 26/26 passed (AP_Project_Test)
- [x] Regression greps: `ex.Message`, `double`, `SaveChanges` outside Services, designer handlers
- [x] Moved registration write out of `Form2.cs` into `AccountService.cs` (form no longer calls `SaveChanges`)
- [x] Commit `merge: ui/redesign into fix/phase1` (`75aa11f`)

## Step 2: GUI smoke test (AP_Project_Test only)
- [x] Fresh schema in `AP_Project_Test` (`FreshSchemaTests` first test)
- [x] Launch with process-scoped `ConnectionStrings__DefaultConnection` (+ `DOTNET_ROOT` for the local .NET 8 runtime)
- [x] Login screen shown ("PC Emporium - Login", responding), `logs\app.log` not created after 10 s
- [x] Extra off-screen harness: all screens construct/load, inline errors set, Esc clears row, Form3 shows

## Step 3: WinForms best practices
- [x] No more hand edits to `*.Designer.cs` for new work (only BUG-036 dead-component removal in sell.Designer.cs/sell.resx)
- [x] `ErrorProvider` inline validation: Sell, Add Product, Stock, Update Ledger, Login, Register (`UI/ValidationUi.cs`)
- [x] Async loading (read-only): Dashboard, Products, Invoices, Ledger, Customer Ledger (ToListAsync, WaitCursor, disable search, finally, 300 ms debounce + CTS, ignore stale)
- [x] Accessibility: AccessibleName, tab order, Ctrl+1..9, F9 Complete Sale, Esc clears cart input row

## Step 4: Cheap UI bugs
- [x] BUG-011 logout hidden main form (Form3.cs; Form1 no longer exits on Form3 close)
- [x] BUG-020 FormClosing subscription on shell only (Form2_FormClosing removed)
- [x] BUG-030 dead Search buttons (already hidden by redesign)
- [x] BUG-031 Products grid headers (already fixed by redesign)
- [x] BUG-035 Add Product retail label (already fixed by redesign)
- [x] BUG-036 unused print components (removed from sell.Designer.cs + sell.resx)
- [x] BUG-037 duplicate TabIndex (already fixed by redesign)
- [x] BUG-029 / BUG-032 dead screens + ghost ledger control (already removed by redesign)

## Final
- [x] Code commit `78e2fd8` (`fix: async read-only screens, inline validation, accessibility and step 4 UI bugs`)
- [x] `design/INTEGRATION_RESULT.md`
- [x] Rule 4 diff stat evidence: only `Services/DashboardService.cs` (193 insertions)
- [x] Docs commit `9831550` (`docs: integration result, step 3 and step 4 changes`)
- [x] Resume checkpoint `task.md` added (status, commits, rules, environment, UNVERIFIED list, re-check commands)
- [x] Re-verified on resume: build 0 warnings / 0 errors, tests 26/26 passed (AP_Project_Test)
