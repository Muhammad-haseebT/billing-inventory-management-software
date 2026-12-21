# 00_SUMMARY — WinFormsApp2 (PC Emporium Inventory & Billing)

Project root audited: `D:\sem 5 AP and HCICG\WinFormsApp2`
Audit mode: READ-ONLY. All findings below were produced by static code reading only (no build, no run, no DB connection).

---

## 1. What the app does

A single-user-per-machine Windows desktop **billing + inventory** application for a PC/electronics shop ("PC Emporium"):

- **Login / self-registration** of application users (`Form1`, `Form2`).
- **Product catalogue** with cost price, retail price and quantity (`addproduct`, `UserControl2`, `stock`).
- **Sales / invoicing**: build a cart, apply % discount, record sale, deduct stock, write `invoice` + `invoicedetail`, generate a PDF invoice, optionally print it (`sell`).
- **Invoice lookup / edit**: load an existing invoice by id, rewrite its line items and stock (`sell`).
- **Invoice list** with search and "open PDF" (`Invoice`).
- **Customer ledger**: per-customer running credit/received totals (`overall`), invoice-level ledger (`Ledger`), **payment entry** that reduces outstanding credit (`upledger`).
- **Stock adjustment**: overwrite qty / cost / retail of a product (`stock`).
- **Reports**: only in-screen totals (stock value, credit/received totals). No date-ranged reports, no backup, no export besides the PDF invoice.

There is **no database migration tool in use**; the schema is created by a hand-written script `CreateDatabase.sql` and mirrored by EF Core fluent mappings in `Data/AppDbContext.cs`.

## 2. Tech stack (versions as declared in code)

| Component | Version | Evidence |
|---|---|---|
| Language / runtime | C#, .NET 8, `net8.0-windows`, WinForms, Nullable enabled, ImplicitUsings | `WinFormsApp2.csproj:5-8` |
| UI framework | Windows Forms + FontAwesome.Sharp 6.6.0 | `WinFormsApp2.csproj:18` |
| ORM | Microsoft.EntityFrameworkCore 8.0.0, EFCore.SqlServer 8.0.0, EFCore.Tools 8.0.0 | `WinFormsApp2.csproj:26-31` |
| Database | Microsoft SQL Server (script says "SQL Server 2019+") | `CreateDatabase.sql:3` |
| Password hashing | BCrypt.Net-Next 4.0.3 | `WinFormsApp2.csproj:34` |
| PDF generation | iTextSharp 5.5.13.4 (.NET Framework-era library, NU1701 suppressed) | `WinFormsApp2.csproj:20,13` |
| PDF view/print | PdfiumViewer 2.13.0 + PdfiumViewer.Native.x86_64.v8-xfa 2018.4.8.256 | `WinFormsApp2.csproj:22-23` |
| Config reader | Microsoft.Extensions.Configuration.Json 8.0.0 | `WinFormsApp2.csproj:37` |
| IDE/solution | Visual Studio 17.12 solution | `WinFormsApp2.sln:4` |

Version freshness: EF Core / Configuration are pinned to **8.0.0 (initial .NET 8 GA)** — later 8.0.x patch releases exist; whether newer patches are required is **UNVERIFIED** (would need NuGet/network check). iTextSharp 5.5.13.4 is a long-deprecated line (last release 2019) and PdfiumViewer native package is from 2018 — flagged as **likely outdated / end-of-life, UNVERIFIED** for the presence of known CVEs.

## 3. How to run (as derived from code)

1. On a machine with SQL Server, run `CreateDatabase.sql` (idempotent; creates DB `AP_Project`, tables and seed rows) — `CreateDatabase.sql:1-202`.
2. Edit `appsettings.json` → `ConnectionStrings:DefaultConnection` to point at that server (currently hardcoded to a server named `HASEEB` with `sa` credentials, value `<REDACTED>`) — `appsettings.json:3`.
3. `dotnet build` then `dotnet run` (or open `WinFormsApp2.sln` in Visual Studio and F5). Entry point: `Program.Main` — `Program.cs:12-57`; first screen `Form1` (login) — `Program.cs:56`.
4. **On a fresh database the seeded `admin` account cannot log in** (seed stores a plaintext password, login verifies with BCrypt) — `CreateDatabase.sql:167-168` vs `Form1.cs:53-54`. Workaround derived from code: use the **Register** button on the login screen to create a new account (`Form1.cs:26-32` → `Form2.cs:47-98`).
5. PDFs are written to `<MyDocuments>\Invoices\<invoiceId>.pdf` — `sell.cs:121-124`.

## 4. Module list with status

| # | Module (file) | Status | Evidence / reason |
|---|---|---|---|
| 1 | Login (`Form1.cs`) | **working** (with BUG-001 caveat) | BCrypt verify `Form1.cs:50-54`; empty-field check `Form1.cs:42-46` |
| 2 | Register (`Form2.cs`) | **working** | regex validation + BCrypt hash `Form2.cs:56-86` |
| 3 | Main shell / navigation (`Form3.cs`) | **partial** | all 10 nav buttons wired (`Form3.Designer.cs:75-294`) but `Form3_FormClosing` is never subscribed (`Form3.cs:146` vs `Form3.Designer.cs:397`) and logout leaves hidden forms behind (`Form3.cs:232-238`) |
| 4 | Dashboard / welcome (`UserControl1.cs`) | **working** (trivial) | `UserControl1.cs:28-42` |
| 5 | Dashboard screen v2 (`dashboard.cs`) | **broken / dead** | never instantiated (grep: no `new dashboard`), only `Load` wired `dashboard.Designer.cs:64` |
| 6 | Products list + stock value (`UserControl2.cs`) | **partial** | data loads `UserControl2.cs:18-38`, but grid headers are wrong (`UserControl2.Designer.cs:307-320`) and Search button handler is empty (`UserControl2.cs:40`) |
| 7 | Add product (`addproduct.cs`) | **partial** | insert works `addproduct.cs:92-100`; no numeric/negative validation (`Convert` at `addproduct.cs:95-97` throws for bad input), retail field has no label (`addproduct.Designer.cs:80`) |
| 8 | Stock adjust (`stock.cs`) | **partial** | update works `stock.cs:88-92`; accepts negative qty (`stock.cs:88`), no price sanity checks |
| 9 | Sell / invoice (`sell.cs`) | **partial / broken** | end-to-end sale works but is non-transactional (`sell.cs:414-417`), stock can go negative (`sell.cs:229-231`), invoice-edit leaves header/ledger stale (`sell.cs:817-892`) |
| 10 | Invoice list (`Invoice.cs`) | **partial** | loads/opens PDFs `Invoice.cs:24-103`; **profit and purchase values are shown under swapped headers** (`Invoice.cs:43-44` vs `Invoice.Designer.cs:75,208,214`) |
| 11 | Invoice-level ledger (`Ledger.cs`) | **working** (semantics diverge from `overall`, see BUG-007) | `Ledger.cs:24-84` |
| 12 | Customer ledger (`overall.cs`) | **working** (Search button dead) | `overall.cs:19-46`; no click handler on `iconButton1` (`overall.Designer.cs:82-102`) |
| 13 | Payment entry (`upledger.cs`) | **partial** | writes `upledger.cs:111-145`; no amount validation, read-modify-write across two contexts (`upledger.cs:86-139`) |
| 14 | PDF invoice + print (`sell.cs`) | **working** | `sell.cs:118-207,449-479` |
| 15 | Invoice preview button | **partial** | tooltip says "Complete Sale (F9/Enter)" (`sell.cs:29`) but handler only previews (`sell.cs:921-929`); no F9/Enter handling exists anywhere in `sell.cs` |
| 16 | Return / credit-note flow | **absent** | no code found for returns/deletion of invoices (grep across `*.cs`) |
| 17 | Backup / restore | **absent** | no backup code found (grep across `*.cs`) |
| 18 | Reports (date-ranged) | **absent / UNVERIFIED requirement** | only in-screen totals (`Ledger.cs:69-84`, `overall.cs:37-46`, `UserControl2.cs:100-130`) |
| 19 | Auth roles / permissions | **absent** | `accounts` has only Username/Password (`CreateDatabase.sql:33-39`) |
| 20 | Empty screen (`UserControl3.cs`) | **dead** | constructor only, never instantiated (`UserControl3.cs:13-19`) |

## 5. Top 10 problems, ordered by impact

1. **Seeded `admin` account cannot log in** — DB seeds a plaintext password, login requires a BCrypt hash. Fresh installs are locked out of the only documented account. `CreateDatabase.sql:167-168`, `Form1.cs:53-54`. (BUG-001, Critical)
2. **Hardcoded database `sa` credentials in `appsettings.json`** (value `<REDACTED>`); the file is not in `.gitignore` (grep of `.gitignore` shows no `appsettings` rule) and is currently untracked but one `git add .` away from being committed with a superuser password. `appsettings.json:3`. (BUG-002, Critical)
3. **A sale is written as 4 independent `SaveChanges` calls with no transaction** — customer, invoice header, line items and stock can be half-applied, leaving an invoice with no lines or stock not deducted. `sell.cs:414-417`. (BUG-003, Critical)
4. **Stock quantity can go negative** — deduction has no check (`sell.cs:229-231`), the UI check uses a cached textbox (`sell.cs:551`) and the schema has no `CHECK (qty >= 0)` (`CreateDatabase.sql:58`). (BUG-004, Critical)
5. **Invoice numbers are `MAX(id)+1` computed outside any lock** — concurrent users / re-entrant clicks produce duplicate-key failures or duplicated numbers. `sell.cs:110-114`. (BUG-005, High)
6. **Editing an invoice updates lines + stock but never the invoice header totals nor the customer's `sale`/`credit`/`recieved`** — reports based on `invoice`/`customer` overstate after any edit. `sell.cs:817-892` vs `sell.cs:301-322`, `sell.cs:243-270`. (BUG-006, High)
7. **Payments update only `customer`, never `invoice.receive`/`invoice.credit`** — the "Ledger" screen (sums invoices) and "Customer Ledger" screen (sums customers) disagree by exactly the paid amount. `upledger.cs:136-137`, `Ledger.cs:73-83`, `overall.cs:41-46`. (BUG-007, High)
8. **Invoice list shows profit and purchase values under swapped column headers.** `Invoice.cs:43-44` vs `Invoice.Designer.cs:75,208,214`. (BUG-008, High)
9. **Invoice edit performs restore → delete → re-insert as three separate DbContext lifetimes** — a failure in the middle permanently inflates stock. `sell.cs:826-867`. (BUG-009, High)
10. **No authorization model**: self-registration is open to anyone with DB access and every account has full rights (sell, payments, price changes). `Form2.cs:47-98`, `CreateDatabase.sql:33-39`. (BUG-010, High)

Runners-up: non-transactional PDF-before-commit (`sell.cs:411-417`), money math in `double` (`sell.cs:53`), unvalidated/negative quantities and discounts (`sell.cs:551-570,602`), orphaned-process logout (`Form3.cs:232-238`).

## 6. Files read / files skipped

**Read in full (source, config, SQL):**
`Program.cs`, `appsettings.json`, `CreateDatabase.sql`, `WinFormsApp2.csproj`, `WinFormsApp2.csproj.user`, `WinFormsApp2.sln`,
`Data/AppDbContext.cs`, `Data/AppDbContextFactory.cs`, `Data/DatabaseService.cs`,
`Models/Account.cs`, `Models/Customer.cs`, `Models/Invoice.cs`, `Models/InvoiceDetail.cs`, `Models/Product.cs`, `.gitattributes`,
`Form1.cs`, `Form2.cs`, `Form3.cs`, `dashboard.cs`, `addproduct.cs`, `stock.cs`, `sell.cs`, `Invoice.cs`, `Ledger.cs`, `overall.cs`, `upledger.cs`,
`UserControl1.cs`, `UserControl2.cs`, `UserControl3.cs`, `Properties/Resources.Designer.cs`.

**Designer files read (full or via targeted line-accurate extraction of controls, columns and event wiring):**
`Form1.Designer.cs`, `Form2.Designer.cs`, `Form3.Designer.cs`, `sell.Designer.cs`, `Invoice.Designer.cs`, `Ledger.Designer.cs`, `overall.Designer.cs`, `addproduct.Designer.cs`, `UserControl1.Designer.cs`, `UserControl2.Designer.cs` (partial), `dashboard.Designer.cs` (partial), `stock.Designer.cs` (wiring/labels), `upledger.Designer.cs` (wiring/labels), `UserControl3.Designer.cs` (no controls).

**Skipped, with reason:**
- `*.resx` (14 files) — resource containers (icons/layout data), no logic; grepped for secrets (`Password|ConnectionString|SELECT`) → **no matches**.
- `Resources/show.png`, `Resources/invisible.png` — binary images.
- `bin/`, `obj/` — build output (excluded by audit rules).
- `.gitignore` — grepped for `appsettings`/`json` rules (relevant result recorded as BUG-002); not read line-by-line.
- `.git` internals — only read-only `git ls-files` / `git status` / `git log` were run to establish which files are tracked (see 01_STRUCTURE.md §5).

**Not done (by design):** build, run, DB connection, migrations, package restore, any state-changing git command. Items that need a runtime or a DB to confirm are marked **UNVERIFIED** throughout.
