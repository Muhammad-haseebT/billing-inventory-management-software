# Project Context (for Claude / project manager)

## Project
WinForms app for shop billing, inventory, ledger, invoices.
Stack: .NET 8 WinForms, EF Core, SQL Server.
Branch now: task/T-003.

## What was done
1. Test guard: database must be AP_Project_Test only. Uses SqlConnectionStringBuilder.
2. Dialog seam: all MessageBox.Show replaced with Dialogs.Show.
3. Silent test host: drives real forms without showing windows.
4. Window seam: FormHost Show/ShowDialog/Hide/Close. Silent mode does not show desktop windows.
5. Tests: 23 silent tests pass. They test login, navigation, empty screens, dialog counts, rendering.
6. Rendering proof: dashboard.png and sell.png saved in ui-audit/screenshots.
7. Unit tests: 39 pass. Build: 0 errors.
8. Reports: T-001, T-002, T-003, AUDIT_T002.

## Important rules
- Never use AP_Project database. Only AP_Project_Test.
- Never open appsettings.json.
- Do not change business logic in Services, Data, Models, migrations, CreateDatabase.sql.
- Local commits only. No push.

## Open gaps
- Full window-handle proof not implemented.
- Empty database state not fully tested on fresh schema.
- Performance budgets not measured.
- FormHost silent mode is basic.

## Next ideas
- Real silent scenarios already added.
- UI upgrade: borders, shadows, margins, spacing.
- Low-end compatibility: Windows 7/8, small RAM, older CPUs.
- Keep animations light. Avoid heavy effects.
- Use simple colors and fonts.
- Test on 1024x768 and low DPI.

## How to run
- Set AP_TEST_CONNECTION.
- dotnet build WinFormsApp2.sln
- dotnet test WinFormsApp2.Tests
- dotnet test WinFormsApp2.UiSilent