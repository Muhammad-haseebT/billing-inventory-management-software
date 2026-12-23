# 01_STRUCTURE — WinFormsApp2

Project root: `D:\sem 5 AP and HCICG\WinFormsApp2`

## 1. Folder tree (build artifacts and `.git` excluded)

```
WinFormsApp2\
├─ WinFormsApp2.sln              Solution (VS 17.12) — 1 project
├─ WinFormsApp2.csproj           Project file: packages, target net8.0-windows, NoWarn NU1701/CS8981
├─ WinFormsApp2.csproj.user      VS per-user subtypes (marks *.cs as Form/UserControl)
├─ appsettings.json              Connection string (CopyToOutputDirectory=Always) — csproj:42-44
├─ CreateDatabase.sql            Idempotent DB creation + seed script (no EF migrations in repo)
│
├─ Program.cs                    ENTRY POINT: error handlers, config load, DB init, runs Form1
├─ Data\
│  ├─ AppDbContext.cs            EF Core model + explicit column/relationship mapping
│  ├─ AppDbContextFactory.cs     IDesignTimeDbContextFactory for `dotnet ef` tooling
│  └─ DatabaseService.cs         static holder of connection string; factory for short-lived contexts
├─ Models\
│  ├─ Account.cs                 → table accounts (PK Username)
│  ├─ Product.cs                 → table product (identity id)
│  ├─ Customer.cs                → table customer (PK cname)
│  ├─ Invoice.cs                 → class InvoiceRecord, table invoice (manually numbered id)
│  └─ InvoiceDetail.cs           → table invoicedetail (composite PK invoiceid+Pname)
│
├─ Form1.cs / .Designer.cs       Login screen (application's first window)
├─ Form2.cs / .Designer.cs       Register screen
├─ Form3.cs / .Designer.cs       MAIN SHELL after login: sidebar + hosts all screens
│
├─ UserControl1.cs               "Dashboard" welcome screen (nav item 1)
├─ UserControl2.cs               "Products" list + stock value (nav item 2)
├─ Invoice.cs                    "Orders" invoice list (nav item 3)
├─ sell.cs                       "Sell" cart/invoice creation + edit (nav item 4) — largest file (933 lines)
├─ addproduct.cs                 "Add Product" (nav item 5)
├─ stock.cs                      "Stock" qty/price overwrite (nav item 6)
├─ Ledger.cs                     "Ledger" invoice-level totals (nav item 7)
├─ upledger.cs                   "Update Ledger" payment entry (nav item 8)
├─ overall.cs                    "Customer Ledger" customer credit/received (nav item 9)
│
├─ dashboard.cs                  DEAD: welcome screen variant, never instantiated
├─ UserControl3.cs               DEAD: empty control, never instantiated
│
├─ Properties\Resources.*        auto-generated resource accessors (show/invisible icons)
├─ Resources\show.png, invisible.png   password-eye icons
└─ *.resx                        per-form resource files (layout/images)
```

Every `X.cs` is paired with `X.Designer.cs` (WinForms `InitializeComponent`) and `X.resx`.

## 2. Entry points

| Entry point | Where | Notes |
|---|---|---|
| Process start | `Program.cs:12` `Main()` | installs global handlers (`Program.cs:17-39`), builds config (`Program.cs:43-46`), `DatabaseService.Initialize` (`Program.cs:53`), runs `Form1` (`Program.cs:56`) |
| Login success → shell | `Form1.cs:60-63` | creates `Form3`, hides `Form1`, wires `Form3.FormClosed → Application.Exit` |
| Register flow | `Form1.cs:26-32` | `Form1 → Form2`; `Form2.FormClosed → Application.Exit` (`Form1.cs:31`) |
| Shell navigation | `Form3.cs:84-238` | each sidebar button calls `BringToFront()` on a pre-created child control (`Form3.Designer.cs:42-50`) |
| Logout | `Form3.cs:232-238` | creates a **new** `Form1` and hides `Form3` (see BUG-011) |
| Design-time EF | `Data/AppDbContextFactory.cs:13-31` | only used by `dotnet ef` |

All child screens are constructed eagerly inside `Form3.InitializeComponent` (`Form3.Designer.cs:42-50`), so **every screen runs its DB queries once at login** (e.g. `sell` ctor `sell.cs:16-50`, `Invoice` ctor `Invoice.cs:9-13`, `Ledger` ctor `Ledger.cs:8-12`).

## 3. Dependencies (as declared) with notes

| Package | Version | csproj line | Notes |
|---|---|---|---|
| FontAwesome.Sharp | 6.6.0 | 18 | icon buttons; current for its major version — UNVERIFIED whether newer |
| iTextSharp | 5.5.13.4 | 20 | legacy .NET Framework library, deprecated line (UNVERIFIED CVE status); NU1701 suppressed `WinFormsApp2.csproj:13` |
| PdfiumViewer | 2.13.0 | 22 | used only for print (`sell.cs:460`) and preview (`sell.cs:905`) |
| PdfiumViewer.Native.x86_64.v8-xfa | 2018.4.8.256 | 23 | native binary from 2018 — likely outdated, UNVERIFIED |
| Microsoft.EntityFrameworkCore | 8.0.0 | 26 | pinned to GA 8.0.0; later 8.0.x patches likely exist — UNVERIFIED |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.0 | 27 | as above |
| Microsoft.EntityFrameworkCore.Tools | 8.0.0 | 28 | design-time only |
| BCrypt.Net-Next | 4.0.3 | 34 | current for the 4.x line — UNVERIFIED |
| Microsoft.Extensions.Configuration.Json | 8.0.0 | 37 | reads `appsettings.json` |

No package is demonstrably broken from code reading; "outdated" flags above are marked **UNVERIFIED** because no package feed was consulted (audit rules forbid installing/restoring).

## 4. Environment variables and config keys

**Environment variables: none used** (grep across `*.cs` for `Environment.GetEnvironmentVariable` → no matches; only `Environment.GetFolderPath` for MyDocuments at `sell.cs:122`, `Invoice.cs:89`).

**Config file:** `appsettings.json` (copied to output, `WinFormsApp2.csproj:42-44`), required (not optional) — `Program.cs:45`.

| Key | Purpose | Set in |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string | `appsettings.json:2-4` (value contains a password → `<REDACTED>` in this audit) |

Read at `Program.cs:48-50` and `Data/AppDbContextFactory.cs:23-25`. Any missing/renamed key throws `InvalidOperationException` at startup. No other keys exist.

**Hardcoded values that behave like config** (should be config but are literals):
- Invoice output folder `<MyDocuments>\Invoices` — `sell.cs:121-122`.
- Company name / address / phone printed on "Company Invoice" — `sell.cs:163-165` (phone number present in code; see BUG-031).
- Seed admin credentials — `CreateDatabase.sql:167-168` (password value `<REDACTED>`).

## 5. Repository state (read-only `git ls-files` / `git status`)

- 2 commits exist (`d6d7ee8` .gitattributes/.gitignore, `599cc20` "Add project files.").
- **Tracked:** 33 files (the original pre-refactor set: Form1/2/3, Program, Invoice, UserControl1/2, dashboard, sell, Properties, resources).
- **Modified but uncommitted:** `Form1.*`, `Form2.*`, `Form3.*`, `Invoice.*`, `Program.cs`, `UserControl1.*`, `UserControl2.*`, `WinFormsApp2.csproj`, `dashboard.*`, `sell.*`.
- **Untracked (never committed):** `Data/`, `Models/`, `CreateDatabase.sql`, `appsettings.json`, `addproduct.*`, `stock.*`, `upledger.*`, `overall.*`, `Ledger.*`, `UserControl3.*`.
- Impact: the EF refactor (Data/Models) and the schema script exist **only as local files**; `.gitignore` has no `appsettings.json` rule (grep of `.gitignore` returned no `appsettings` match) → committing later would publish the `sa` password (BUG-002). Also **no backup of the current uncommitted work exists in git** (roadmap Phase 0).
