# 04_DATABASE — WinFormsApp2

Source of truth used: `CreateDatabase.sql` (schema + seed) cross-checked against the EF mappings in `Data/AppDbContext.cs` and the attribute mappings in `Models/*.cs`. **No live database was connected to** (audit rule 4); everything below is from files. Runtime state of an actual deployed DB is **UNVERIFIED**.

Database: `AP_Project` on SQL Server (`CreateDatabase.sql:9-19`). Tables created: 5.

---

## 1. Tables, columns, keys, constraints, indexes

### 1.1 `dbo.accounts` — application users
`CreateDatabase.sql:33-39` · model `Models/Account.cs` · mapping `Data/AppDbContext.cs:27-33`

| Column | Type | Null | Default | Key/constraint |
|---|---|---|---|---|
| `Username` | NVARCHAR(100) | NOT NULL | — | **PK** `PK_accounts` (`CreateDatabase.sql:38`) |
| `Password` | NVARCHAR(200) | NOT NULL | — | — (stores BCrypt hash at runtime; seed stores plaintext) |

Indexes: PK only. **No `role`, no lockout fields, no timestamps.**

### 1.2 `dbo.product` — inventory items
`CreateDatabase.sql:54-64` · model `Models/Product.cs` · mapping `Data/AppDbContext.cs:36-46`

| Column | Type | Null | Default | Key/constraint |
|---|---|---|---|---|
| `id` | INT IDENTITY(1,1) | NOT NULL | — | **PK** `PK_product` |
| `name` | NVARCHAR(200) | NOT NULL | — | **UNIQUE** `UQ_product_name` (`CreateDatabase.sql:63`) |
| `qty` | INT | NOT NULL | 0 `DF_product_qty` | **no CHECK ≥ 0** |
| `price` | DECIMAL(18,2) | NOT NULL | 0 `DF_product_price` | cost/purchase price (`CreateDatabase.sql:59`) |
| `retail` | DECIMAL(18,2) | NOT NULL | 0 `DF_product_retail` | selling price (`CreateDatabase.sql:60`) |

Indexes: PK + unique(name). No index on `qty` (not needed unless filtered queries grow).

### 1.3 `dbo.customer` — customers + running balances
`CreateDatabase.sql:80-88` · model `Models/Customer.cs` · mapping `Data/AppDbContext.cs:49-58`

| Column | Type | Null | Default | Key/constraint |
|---|---|---|---|---|
| `cname` | NVARCHAR(200) | NOT NULL | — | **PK** `PK_customer` |
| `credit` | DECIMAL(18,2) | NOT NULL | 0 | outstanding amount owed |
| `recieved` | DECIMAL(18,2) | NOT NULL | 0 | cumulative received (original typo preserved — `CreateDatabase.sql:71`) |
| `sale` | DECIMAL(18,2) | NOT NULL | 0 | cumulative sale total |

Indexes: PK only. **All three money columns are derived/aggregate values** (see §3).

### 1.4 `dbo.invoice` — invoice headers
`CreateDatabase.sql:103-119` · model `Models/Invoice.cs` (class `InvoiceRecord`) · mapping `Data/AppDbContext.cs:61-83`

| Column | Type | Null | Default | Key/constraint |
|---|---|---|---|---|
| `id` | INT (**not** identity) | NOT NULL | — | **PK** `PK_invoice`; set manually in code (`Models/Invoice.cs:16`, `Data/AppDbContext.cs:66`) |
| `customer_name` | NVARCHAR(200) | NOT NULL | — | **FK** `FK_invoice_customer` → `customer(cname)` (`CreateDatabase.sql:117-118`) |
| `invoice_path` | NVARCHAR(500) | NULL | — | PDF path (`sell.cs:124`) |
| `date` | DATETIME | NOT NULL | `GETDATE()` `DF_invoice_date` | code writes `DateTime.Now` explicitly (`sell.cs:312`) |
| `sale` | DECIMAL(18,2) | NOT NULL | 0 | gross sale of this invoice |
| `profit` | DECIMAL(18,2) | NOT NULL | 0 | `totalSale - totalPurchase` (`sell.cs:415`) |
| `loss` | DECIMAL(18,2) | NOT NULL | 0 | **always written as 0** (`sell.cs:315`), never read anywhere |
| `purchase` | DECIMAL(18,2) | NOT NULL | 0 | cost of goods (`sell.cs:415`) |
| `receive` | DECIMAL(18,2) | NOT NULL | 0 | cash received at sale time (`sell.cs:317`) |
| `credit` | DECIMAL(18,2) | NOT NULL | 0 | `sale - receive` (`sell.cs:318`) |

Indexes: PK only. **No index on `customer_name` or `date`** although both are used for filtering/sorting (`Invoice.cs:31,123-126`, `Ledger.cs:35,38`) → table scans on those screens (size-dependent, UNVERIFIED impact).

### 1.5 `dbo.invoicedetail` — line items
`CreateDatabase.sql:136-151` · model `Models/InvoiceDetail.cs` · mapping `Data/AppDbContext.cs:86-112`

| Column | Type | Null | Default | Key/constraint |
|---|---|---|---|---|
| `invoiceid` | INT | NOT NULL | — | **PK part 1**; **FK** → `invoice(id)` **ON DELETE CASCADE** (`CreateDatabase.sql:147-148`) |
| `Pname` | NVARCHAR(200) | NOT NULL | — | **PK part 2** (`CreateDatabase.sql:146`); **no FK to `product`** |
| `Qty` | INT | NOT NULL | — | — (can be negative in principle) |
| `price` | DECIMAL(18,2) | NOT NULL | — | unit price at sale time (snapshot) |
| `discount` | **FLOAT** | NOT NULL | 0 `DF_invoicedetail_discount` | percent (`CreateDatabase.sql:142`) |
| `tp` | DECIMAL(18,2) | NOT NULL | — | line total after discount (`Models/InvoiceDetail.cs:30-32`) |
| `cname` | NVARCHAR(200) | NOT NULL | — | **FK** → `customer(cname)` (`CreateDatabase.sql:149-150`) |

Indexes: composite PK only. FKs have **no supporting indexes** (SQL Server does not auto-index FKs) → cascade delete and customer lookups scan.

## 2. ER diagram

```mermaid
erDiagram
    accounts {
        nvarchar_100 Username PK
        nvarchar_200 Password
    }
    product {
        int id PK
        nvarchar_200 name UK
        int qty
        decimal_18_2 price
        decimal_18_2 retail
    }
    customer {
        nvarchar_200 cname PK
        decimal_18_2 credit
        decimal_18_2 recieved
        decimal_18_2 sale
    }
    invoice {
        int id PK
        nvarchar_200 customer_name FK
        nvarchar_500 invoice_path
        datetime date
        decimal_18_2 sale
        decimal_18_2 profit
        decimal_18_2 loss
        decimal_18_2 purchase
        decimal_18_2 receive
        decimal_18_2 credit
    }
    invoicedetail {
        int invoiceid PK_FK
        nvarchar_200 Pname PK
        int Qty
        decimal_18_2 price
        float discount
        decimal_18_2 tp
        nvarchar_200 cname FK
    }
    customer ||--o{ invoice : "customer_name"
    invoice ||--|{ invoicedetail : "invoiceid CASCADE"
    customer ||--o{ invoicedetail : "cname"
    product o--o{ invoicedetail : "Pname (NO FK — name only)"
    accounts }o--o{ customer : "none (no link)"
```

## 3. Missing constraints, duplicate/derived data, code-vs-schema mismatches

### 3.1 Missing constraints (all confirmed against `CreateDatabase.sql`)

| # | Missing | Where it bites | Evidence |
|---|---|---|---|
| M1 | `CHECK (qty >= 0)` on `product.qty` | negative stock from `sell.cs:229-231` or manual entry `stock.cs:88` | `CreateDatabase.sql:58` |
| M2 | `CHECK (discount BETWEEN 0 AND 100)` on `invoicedetail.discount` | discount >100% makes `tp` negative (`sell.cs:602-609`) | `CreateDatabase.sql:142` |
| M3 | `CHECK (qty > 0)` on `invoicedetail.Qty` | negative qty line would increase stock | `CreateDatabase.sql:140` |
| M4 | FK `invoicedetail.Pname` → `product(name)` | deleting/renaming a product orphans line items; `product.name` is UNIQUE so an FK is feasible | `CreateDatabase.sql:139` |
| M5 | Any uniqueness/sequencing guarantee for `invoice.id` (app-managed) | `MAX(id)+1` race → duplicate PK (`sell.cs:110-114`) | `CreateDatabase.sql:105,116` |
| M6 | Indexes on `invoice.customer_name`, `invoice.date` | per-keystroke search + sort = scan | `CreateDatabase.sql:103-119` |
| M7 | A `payment` table (payments are only column updates on `customer`) | no payment history, no way to recompute `invoice.credit` | absent from `CreateDatabase.sql` |
| M8 | `role`/permissions on `accounts` | every user is admin (BUG-010) | `CreateDatabase.sql:33-39` |
| M9 | Timestamps / audit columns on any table | no created-by/updated-by, no optimistic concurrency (`rowversion`) → last-write-wins everywhere | `CreateDatabase.sql` (absent) |
| M10 | `NOT NULL`/default consistency is fine, but **no CHECK on `customer` money ≥ 0** | `upledger.cs:136` can push `credit` negative (over-payment) or `recieved` negative (negative amount entry) | `CreateDatabase.sql:83-85` |

### 3.2 Derived / duplicated data (drift risk)

1. **`customer.credit / recieved / sale` duplicate `invoice` aggregates.** They are incremented in `UpsertCustomer` (`sell.cs:264-266`) and decremented by payments (`upledger.cs:136-137`), while `invoice.receive/credit` are never touched by payments → the two screens disagree (BUG-007).
2. **`invoice.sale/profit/purchase/credit` duplicate `Σ invoicedetail.tp`** but are not re-derived after an invoice edit (BUG-006) → header and lines can disagree permanently.
3. **`invoicedetail.price` vs `product.retail`**: price is snapshotted at sale time (good), but the *edit* flow re-reads prices from the grid, which was loaded from the old snapshot — so re-saving an old invoice keeps old prices even if retail changed (behaviour, not necessarily a defect; flagged as open question).

### 3.3 Code ↔ schema mismatches

| # | Code | Schema | Effect |
|---|---|---|---|
| C1 | Seed admin password plaintext `CreateDatabase.sql:167-168` | login expects BCrypt hash `Form1.cs:54` | seeded admin cannot log in (BUG-001) |
| C2 | `discount` is `double` in C# (`Models/InvoiceDetail.cs:28`) | `FLOAT` (`CreateDatabase.sql:142`) | binary-fraction rounding in a money flow (BUG-013) |
| C3 | `date` set client-side `DateTime.Now` (`sell.cs:312`) | column default `GETDATE()` server clock (`CreateDatabase.sql:108`) | mixed clocks if server ≠ client timezone; "same day" check `sell.cs:334-336` uses client clock |
| C4 | `invoice.loss` always 0 (`sell.cs:315`) | column exists with default 0 (`CreateDatabase.sql:111`) | dead column; never displayed (`Invoice.cs:37-47` skips it) |
| C5 | EF `OnDelete(Restrict)` for both customer FKs (`Data/AppDbContext.cs:82,111`) | script FKs have no `ON DELETE` → `NO ACTION` (`CreateDatabase.sql:117-118,149-150`) | equivalent behaviour — **no mismatch** (recorded for completeness) |
| C6 | EF `ValueGeneratedNever` on `invoice.id` (`Data/AppDbContext.cs:66`) | `id INT NOT NULL`, no identity (`CreateDatabase.sql:105`) | matches — but means app must always supply the id (`sell.cs:113`) |
| C7 | Grid writes 9 values into a 10-column invoice grid (`Invoice.cs:37-47`) | column order in `Invoice.Designer.cs:75` puts `Purchase` before `profit` | **profit/purchase shown swapped** (BUG-008); `loss` column not present in grid at all |
| C8 | No table for `product` supplier/cost history | `product.price` is a single mutable column (`stock.cs:89`) | historical profit depends on the *current* cost price when an invoice is edited (`sell.cs:397-398` reads live prices) → past profit figures can change retroactively |

### 3.4 Seed data (`CreateDatabase.sql:163-188`)

- 1 admin account (`admin`, password `<REDACTED>`) — unusable for login, see C1.
- 3 products: Wireless Mouse (qty 50, cost 450.00, retail 750.00), USB Keyboard (30, 800.00, 1300.00), HDMI Cable 2m (100, 150.00, 280.00) — `CreateDatabase.sql:175-188`.
- No customers/invoices seeded (FK-safe).

### 3.5 Backup/restore

Not present in schema or code (see `03_WORKFLOWS.md` §9).
