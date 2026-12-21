# 02_ARCHITECTURE — WinFormsApp2

All diagrams are derived from static code reading; references are `path:line`.

## 1. Overall architecture

```mermaid
flowchart TB
    subgraph UI["WinForms UI (single process, UI thread)"]
        F1["Form1 Login<br/>Form1.cs"]
        F2["Form2 Register<br/>Form2.cs"]
        F3["Form3 Shell / sidebar<br/>Form3.cs:84-238"]
        S1["UserControl1 Dashboard"]
        S2["UserControl2 Products"]
        S3["Invoice list<br/>Invoice.cs"]
        S4["sell (cart + invoice)<br/>sell.cs"]
        S5["addproduct"]
        S6["stock"]
        S7["Ledger"]
        S8["upledger (payment)"]
        S9["overall (customer ledger)"]
    end

    subgraph DATA["Data layer"]
        DS["DatabaseService<br/>Data/DatabaseService.cs:36-47<br/>new AppDbContext per call"]
        CTX["AppDbContext<br/>Data/AppDbContext.cs"]
        CFG["appsettings.json<br/>ConnectionStrings:DefaultConnection"]
    end

    subgraph DB["SQL Server"]
        T1[("accounts")]
        T2[("product")]
        T3[("customer")]
        T4[("invoice")]
        T5[("invoicedetail")]
    end

    subgraph FILES["File system"]
        PDF[("MyDocuments/Invoices/<id>.pdf<br/>sell.cs:121-124")]
    end

    F1 -->|login ok| F3
    F1 -->|Register| F2
    F2 -->|back| F1
    F3 --> S1 & S2 & S3 & S4 & S5 & S6 & S7 & S8 & S9
    S4 --> PDF
    S3 -->|open PDF via shell| PDF
    S1 & S2 & S3 & S4 & S5 & S6 & S7 & S8 & S9 --> DS
    CFG --> DS
    DS --> CTX
    CTX --> T1 & T2 & T3 & T4 & T5
```

**Key architectural facts**

- **No service/repository layer.** Each UserControl talks to `DatabaseService.CreateContext()` directly (e.g. `sell.cs:86`, `Invoice.cs:28`, `upledger.cs:63`).
- **A brand-new `AppDbContext` per operation** by explicit design — `Data/DatabaseService.cs:8-15`. Consequence: every logical business action spans multiple contexts and therefore **cannot be atomic** (see BUG-003/009).
- **No background threads / async**: all queries run synchronously on the UI thread (every handler is `void` + `SaveChanges()`), so large tables will freeze the UI (BUG-022).
- **No raw SQL anywhere**: grep for `SELECT |INSERT INTO|DELETE FROM|UPDATE .* SET` in `*.cs` → no matches; all access is LINQ/EF (SQL-injection class issues are absent; comments at `Form1.cs:36`, `Invoice.cs:107`, `Ledger.cs:21` confirm older injection was removed).

## 2. Module dependencies (who constructs / calls whom)

```mermaid
flowchart LR
    Program["Program.Main<br/>Program.cs:12"] -->|new Form1| F1["Form1 (login)"]
    F1 -->|new Form2 :26-32| F2["Form2 (register)"]
    F1 -->|new Form3 :60-63| F3["Form3 (shell)"]
    F3 -->|ctor runs InitializeComponent, creates ALL screens| U1["UserControl1"]
    F3 --> U2["UserControl2"]
    F3 --> INV["Invoice"]
    F3 --> SEL["sell"]
    F3 --> AP["addproduct"]
    F3 --> ST["stock"]
    F3 --> LDG["Ledger"]
    F3 --> ULG["upledger"]
    F3 --> OVR["overall"]
    F3 -->|logout :232-238| F1B["new Form1"]

    U2 -.hidden ghost instance.-> LDG["Ledger<br/>UserControl2.Designer.cs:251-258"]
    U1 -->|reads static| FS["static Form1.f<br/>Form1.cs:10"]
    F3 -->|status bar reads| FS
    DASH["dashboard (DEAD)"] -.never constructed.-> X["-"]
    UC3["UserControl3 (DEAD, empty)"] -.never constructed.-> X

    SEL --> GEN["GenerateInvoice / PDF<br/>sell.cs:118-144"]
    SEL --> PRINT["PrintInvoice (PdfiumViewer)<br/>sell.cs:449-479"]
```

Notes:
- `Form1.f` (static) and `Form1.tb` (public TextBox) are used as a global "current user" store — `Form1.cs:9-17`, consumed at `Form3.cs:172`, `UserControl1.cs:32-35`, `dashboard.cs:22`.
- Dead code: `dashboard.cs` and `UserControl3.cs` are compiled but never instantiated (grep `new dashboard|userControl3` → only `Form3.cs:146` matched an unrelated pattern).
- `sell` ↔ `Invoice` are separate screens with **no shared state**: editing happens only by typing an invoice id into `sell.textBox10` (`sell.cs:749-786`).

## 3. Request / data flow — recording one sale

```mermaid
sequenceDiagram
    actor U as User
    participant S as sell screen<br/>sell.cs
    participant DB as SQL Server<br/>(via AppDbContext)
    participant FS as MyDocuments/Invoices

    U->>S: pick product + qty + discount, "Add to cart"<br/>sell.cs:542-627
    S->>DB: read product qty/price/retail<br/>sell.cs:503-515
    S->>S: validate qty vs cached textbox<br/>sell.cs:551-563 (in-memory only)
    U->>S: click "Sell"<br/>sell.cs:351
    S->>S: validate customer name + cart<br/>sell.cs:355-368
    S->>DB: warn if same customer invoiced today<br/>sell.cs:329-347
    S->>DB: read cost prices for profit<br/>sell.cs:386-389
    S->>S: invoiceId = MAX(id)+1<br/>sell.cs:406
    S->>FS: write PDF (file created BEFORE db save)<br/>sell.cs:411
    Note over S,DB: 4 separate DbContexts / SaveChanges — NO transaction
    S->>DB: 1) upsert customer<br/>sell.cs:414 → sell.cs:243-270
    S->>DB: 2) insert invoice header<br/>sell.cs:415 → sell.cs:301-322
    S->>DB: 3) insert invoice details<br/>sell.cs:416 → sell.cs:275-296
    S->>DB: 4) deduct stock (qty -= n, no floor)<br/>sell.cs:417 → sell.cs:214-238
    S-->>U: "Sale recorded successfully" MessageBox<br/>sell.cs:236, 420-424
    U->>S: optional Print<br/>sell.cs:426-427 → sell.cs:449-479
    S->>S: clear cart, reload product list<br/>sell.cs:430-436
```

Failure behaviour at each step (code-level):

| Step | On failure |
|---|---|
| PDF write (`sell.cs:127-143`) | swallowed by `GenerateInvoice`'s own try/catch (message shown, method returns normally) → **the DB save at `sell.cs:414-417` still runs** even though the PDF failed, and `invoice_path` may point at a non-existent file (BUG-015) |
| customer upsert (`sell.cs:414`) | exception → `catch` at `sell.cs:438-444` → nothing else written (safe) |
| invoice header (`sell.cs:415`) | exception → customer already updated (**customer totals inflated with no invoice**) |
| details (`sell.cs:416`) | exception → header exists with **zero lines**; stock untouched |
| stock deduct (`sell.cs:417`) | exception → invoice + lines saved, **stock never reduced** |
| mid-way crash / power loss | same partial states; there is no compensating logic |

## 4. Navigation / screen flow

```mermaid
flowchart LR
    subgraph sidebar["Form3 sidebar (Form3.Designer.cs:169-178)"]
        B1["Dashboard<br/>iconButton1"] --> U1
        B2["Products<br/>iconButton2"] --> U2
        B3["Orders<br/>iconButton3"] --> INV
        B4["Sell<br/>iconButton4"] --> SEL
        B5["Add Product<br/>iconButton5"] --> AP
        B6["Stock<br/>iconButton6"] --> ST
        B7["Ledger<br/>iconButton7"] --> LDG
        B8["Update Ledger<br/>iconButton8"] --> ULG
        B9["Customer Ledger<br/>iconButton9"] --> OVR
        B10["Logout<br/>iconButton10"] --> LOGOUT["new Form1<br/>Form3.cs:232-238"]
    end
```

All buttons are wired (`Form3.Designer.cs:75,97,119,141,163,206,228,250,272,294`); each simply calls `BringToFront()` on a pre-created control — no lazy loading, no refresh-on-show (data loaded only in constructors / on user action, e.g. `Invoice` loads once in its ctor `Invoice.cs:12` and only refreshes via its own refresh button `Invoice.cs:151-154`).
