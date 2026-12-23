# App Description (for Claude / project manager)

## 1. What the app is
This is a desktop shop management app. It runs on Windows.
It helps a small shop manage products, stock, sales, invoices, customers, and payments.
The app is called PC Emporium in the UI.

## 2. Main user flow
1. User opens app and sees login screen.
2. User logs in with username and password.
3. User sees dashboard with shop summary.
4. User can open screens from left sidebar:
   - Dashboard
   - Sell
   - Invoices
   - Products
   - Add Product
   - Stock
   - Ledger
   - Customer Ledger
   - Update Ledger
5. User can log out and go back to login screen.

## 3. Technology
- Language: C#
- Framework: .NET 8 Windows Forms
- UI: WinForms with custom theme
- Database: SQL Server via EF Core
- Packages: iTextSharp, PdfiumViewer, BCrypt, FontAwesome.Sharp, EF Core SQL Server
- Config: appsettings.json plus environment variables

## 4. Project structure
- Root forms: Form1 login, Form2 register, Form3 main shell
- Screens: sell, stock, addproduct, upledger, Invoice, Ledger, overall
- User controls: UserControl1 dashboard, UserControl2 products
- Services: AccountService, ProductService, SaleService, PaymentService, DashboardService
- Data: AppDbContext, DatabaseService, SchemaCheck
- Models: Account, Product, Invoice, InvoiceDetail, Customer, Payment, PaymentAllocation
- UI helpers: Dialogs, FormHost, Theme, ValidationUi, TabOrder, AppExit, Toast
- Testing: WinFormsApp2.Tests, WinFormsApp2.UiSilent, WinFormsApp2.UiTests

## 5. Data model
- account: username, password
- product: id, name, qty, cost price, retail price
- invoice: id, customer name, date, sale, profit, loss, purchase, receive, credit, invoice path
- invoice_detail: invoice id, product name, qty, price, discount, line total, customer name, cost
- customer: name, credit, received, sale
- payment: id, customer name, amount, created date
- payment_allocation: payment id, invoice id, amount

## 6. Business rules
- Login uses BCrypt password check.
- Register validates username and password format.
- Product names must be unique.
- Quantity cannot be negative.
- Sale creates invoice and invoice details.
- Sale deducts stock.
- Received amount cannot be more than sale total.
- Customer credit and received totals are updated.
- Payment is allocated to unpaid invoices oldest first.
- Payment cannot be more than outstanding credit.
- Invoice numbers are locked with UPDLOCK and HOLDLOCK.

## 7. Services
- AccountService.Register: creates account in one transaction.
- ProductService.AddProduct and UpdateProduct: product writes.
- SaleService.CreateSale: sale write transaction.
- SaleService.UpdateSale: edit invoice transaction.
- SaleService.SaveInvoicePath: saves PDF path.
- PaymentService.RecordPayment: payment allocation transaction.
- DashboardService.LoadAsync: read only dashboard data.

## 8. UI system
- Theme.cs applies colors, fonts, button styles, grid styles.
- Forms use ErrorProvider for inline validation.
- Form3 is the main shell with sidebar and top bar.
- Navigation uses BringToFront for each screen.
- Ctrl+1 to Ctrl+9 switch screens.
- F9 completes sale on Sell screen.
- Esc clears sell input row.
- Settings button opens store profile dialog.
- Toast shows short success messages.

## 9. PDF and printing
- Sale creates PDF in Documents\Invoices folder.
- PDF uses iTextSharp.
- Print preview uses PdfiumViewer.
- Print dialog uses system print dialog.

## 10. Configuration and startup
- Program.Main reads appsettings.json.
- Environment variable ConnectionStrings__DefaultConnection overrides config.
- DatabaseService.Initialize sets DB connection.
- SchemaCheck.EnsureSchemaVersion checks schema version.
- Errors are logged to logs\app.log.

## 11. Testing
- Unit tests: 39 pass.
- Silent UI tests: 23 pass.
- Test database must be AP_Project_Test only.
- TestGuard checks database name.
- Dialogs are recorded in tests.
- FormHost supports Real and Silent modes.
- Silent tests drive login, navigation, empty screens, and rendering.

## 12. Safety rules
- Never use AP_Project database.
- Never open or print appsettings.json.
- Do not change Services, Data, Models, migrations, CreateDatabase.sql for UI work.
- Local commits only. No push.

## 13. Known gaps
- Full window handle sampling not implemented.
- Empty database state needs fresh schema verification.
- Performance budgets not measured.
- Low-end Windows 7 and Windows 8 compatibility not verified.
- Full accessibility and visual appearance not manually verified.

## 14. Future UI upgrade ideas
- Add consistent borders, margins, and spacing.
- Use simple shadows only where needed.
- Keep animations light.
- Support 1024x768 and low DPI.
- Test on Windows 7, Windows 8, and Windows 10.
- Keep memory use low.
- Avoid heavy graphics effects.
- Keep fonts readable on old monitors.

## 15. How to build and run
- .NET SDK path: $USERPROFILE/.dotnet-sdk8/dotnet.exe
- Build: dotnet build WinFormsApp2.sln
- Unit tests: set AP_TEST_CONNECTION then dotnet test WinFormsApp2.Tests
- Silent tests: set AP_TEST_CONNECTION then dotnet test WinFormsApp2.UiSilent
- Database: AP_Project_Test only