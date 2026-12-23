# Billing & Inventory Management Software

A Windows desktop application for a computer-hardware retail shop. It tracks products and stock, records sales with itemised invoices, and keeps customer ledgers with payments and credit.

Built as a .NET 8 WinForms application on top of SQL Server via Entity Framework Core.

---

## Features

**Accounts**
- Register and sign in. Passwords are hashed with BCrypt, never stored in plain text.
- A single login form is reused for login and logout.

**Inventory**
- Add products with quantity, cost price and retail price.
- Live stock levels. Stock decreases automatically when a sale is saved.
- Stock screen lists every product with its current quantity and margin.

**Selling**
- Cart grid. Add items with quantity, retail price and discount percent.
- Line totals and profit are calculated per row, rounded to 2 decimals.
- Sale is saved in one database transaction: invoice header, invoice lines, stock decrement and customer ledger.
- Warning when the same customer already has an invoice today.
- PDF invoice (Estimated / Company / Proforma) generated after the sale commits, then optional print.
- Load and edit an existing invoice.

**Ledgers and reports**
- Customer ledger with sale, received, credit and balance per customer.
- Payment records with allocation across invoices.
- Daily and overall sales, profit and loss summary.

**Desktop polish**
- Keyboard shortcuts: `Ctrl+1`..`Ctrl+9` for navigation, `F9` to complete a sale, `Esc` to clear the input row.
- High-DPI aware, themed sidebar shell, empty and error states on every screen.
- Unhandled errors are written to a log file and shown to the user with an error ID.

---

## Tech stack

| Area | Choice |
|---|---|
| Runtime | .NET 8 (`net8.0-windows`) |
| UI | Windows Forms |
| Data access | Entity Framework Core 8 (SQL Server provider) |
| Database | Microsoft SQL Server (database `AP_Project`) |
| Password hashing | BCrypt.Net-Next |
| PDF invoice | iTextSharp 5.5.13.4 |
| PDF preview and print | PdfiumViewer |
| Icons | FontAwesome.Sharp |
| Config | `appsettings.json` + environment variable override |

---

## Project layout

```
WinFormsApp2.sln
├─ Form1 / Form2 / Form3        Login, register, main shell
├─ sell / stock / addproduct    Sales, stock, product screens
├─ Invoice / Ledger / overall   Invoice, customer ledger, summary screens
├─ upledger / UserControl1/2    Payment and product list screens
├─ Data/                        DbContext, DatabaseService, schema check
├─ Models/                      EF entities and input DTOs
├─ Services/                    SaleService, AccountService, ProductService, PaymentService, ...
├─ UI/                          Theme, dialogs, validation, empty state, form host
├─ Config/                      ConfigService (appsettings reader)
├─ migrations/                  SQL upgrade scripts (001, 002, check constraints)
├─ CreateDatabase.sql           Fresh-install schema and seed data
├─ WinFormsApp2.Tests/          xUnit integration tests (real SQL Server test DB)
├─ WinFormsApp2.UiTests/        UI tests
├─ WinFormsApp2.UiSilent/       Off-screen UI harness
├─ WinFormsApp2.Seed/           Test data seeder
└─ docs/                        PRD, architecture, task board, deliverables
```

---

## Setup

### Requirements

- Windows 10 or 11
- Visual Studio 2022 (17.8 or later) with the **.NET desktop development** workload, or the .NET 8 SDK
- SQL Server 2019 or later (Express is enough), reachable from your machine

### Steps

1. Clone the repository.
   ```
   git clone https://github.com/Muhammad-haseebT/billing-inventory-management-software.git
   cd WinFormsApp2
   ```
2. Create your local settings file from the example.
   ```
   copy appsettings.example.json appsettings.json
   ```
3. Put your own SQL Server connection string in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=AP_Project;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
     }
   }
   ```
   `appsettings.json` is ignored by git. Do not commit it.
4. Create the database. Open `CreateDatabase.sql` in SQL Server Management Studio or Azure Data Studio and run it. The script is safe to run more than once.
5. Build and run.
   ```
   dotnet build -c Release
   dotnet run
   ```
   Or press `F5` in Visual Studio.
6. Register an account on the login screen. No default account is created.

The connection string can also come from an environment variable, which wins over the file:

```
set ConnectionStrings__DefaultConnection=Server=...;Database=AP_Project;User Id=sa;Password=...;TrustServerCertificate=True;
```

---

## Database setup

| Script | Use |
|---|---|
| `CreateDatabase.sql` | Fresh install. Creates the database, all tables, indexes, check constraints and 3 sample products. |
| `migrations/001_phase1.sql` | Upgrades an existing Phase 0 database to the Phase 1 schema. |
| `migrations/002_reconcile.sql` | Adds payment records for old customer-only receipts. |
| `migrations/Phase1_CheckConstraints.sql` | Adds and verifies the data-integrity check constraints. |

Tables: `accounts`, `product`, `customer`, `invoice`, `invoicedetail`, `payment`, `payment_allocation`, `schema_version`.

---

## Tests

The tests use a real SQL Server database. Set `AP_TEST_CONNECTION` to a database name that contains the word `test` first; a guard refuses to run against any other database.

```
set AP_TEST_CONNECTION=Server=localhost;Database=AP_Project_test;User Id=sa;Password=...;TrustServerCertificate=True;
dotnet test
```

---

## Screenshots

Placeholder — add the images and keep the file names below.

| Screen | Image |
|---|---|
| Login | `docs/screenshots/login.png` |
| Dashboard | `docs/screenshots/dashboard.png` |
| Sell | `docs/screenshots/sell.png` |
| Stock | `docs/screenshots/stock.png` |
| Customer ledger | `docs/screenshots/ledger.png` |
| PDF invoice | `docs/screenshots/invoice-pdf.png` |

---

## License note

The PDF invoice feature uses **iTextSharp 5.5.13.4**, which is licensed under **AGPL v3**. Under AGPL you must release the source of the application to users who use it over a network, or buy a commercial iText licence from Apryse. This is a licensing concern for distribution, not a code problem. If the application is sold or shipped to a client, either buy the licence or replace the PDF writer with a permissive library before release.
