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
- [ ] Commit `merge: ui/redesign into fix/phase1`

## Step 2: GUI smoke test (AP_Project_Test only)
- [ ] Fresh schema in `AP_Project_Test`
- [ ] Launch with process-scoped `ConnectionStrings__DefaultConnection`
- [ ] Login screen shown, `logs\app.log` clean after 10 s

## Step 3: WinForms best practices
- [ ] No more hand edits to `*.Designer.cs` (new layout/styling in `.cs` partials)
- [ ] `ErrorProvider` inline validation: Sell, Add Product, Stock, Update Ledger, Login, Register
- [ ] Async loading (read-only): Dashboard, Products, Invoices, Ledger, Customer Ledger (ToListAsync, WaitCursor, disable search, finally, 300 ms debounce + CTS, ignore stale)
- [ ] Accessibility: AccessibleName, tab order, Ctrl+1..9, F9 Complete Sale, Esc clears cart input row

## Step 4: Cheap UI bugs
- [ ] BUG-011 logout hidden main form
- [ ] BUG-020 FormClosing subscriptions (confirm on shell only)
- [ ] BUG-030 dead Search buttons
- [ ] BUG-031 Products grid headers
- [ ] BUG-035 Add Product retail label
- [ ] BUG-036 unused print components
- [ ] BUG-037 duplicate TabIndex
- [ ] BUG-029 / BUG-032 dead screens + ghost ledger control

## Final
- [ ] `design/INTEGRATION_RESULT.md`
- [ ] Rule 4 diff stat evidence
- [ ] Final commit
