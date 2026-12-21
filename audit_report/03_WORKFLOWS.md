# 03_WORKFLOWS — WinFormsApp2

Snippets are copied verbatim (≤30 lines) with `path:line`. All flows were derived by static reading; nothing was executed.

> Note on "supplier": the schema and code contain **no supplier entity** (`CreateDatabase.sql` defines only accounts/product/customer/invoice/invoicedetail). The closest concepts are `product.price` (purchase cost, `CreateDatabase.sql:59`) and `invoice.purchase` (`CreateDatabase.sql:112`). Supplier ledger = **absent**, recorded as an open question in `08_FIX_ROADMAP.md`.

---

## 1. Login

```mermaid
flowchart LR
    A[Form1 shown<br/>Program.cs:56] --> B[Form1_Load: ping DB<br/>Form1.cs:77-94]
    B -->|fail| B1[MessageBox: cannot connect<br/>Form1.cs:88-92] --> B
    B --> C[Enter / Login button<br/>Form1.cs:38]
    C --> D{fields empty?}
    D -->|yes| D1[warn Form1.cs:44]
    D --> E[SELECT account by username<br/>Form1.cs:50-51]
    E --> F{BCrypt.Verify<br/>Form1.cs:53-54}
    F -->|ok| G[new Form3, hide Form1<br/>Form1.cs:60-63]
    F -->|no| H[Invalid Username or Password<br/>Form1.cs:67]
```

Steps: `Form1` (UI) → `button2_Click` (handler, `Form1.cs:38`) → `DatabaseService.CreateContext()` (`Form1.cs:48`) → LINQ `FirstOrDefault` on `Accounts` (`Form1.cs:50-51`) → `BCrypt.Verify` (`Form1.cs:54`) → `Form3` (`Form1.cs:60-63`).

```csharp
// Form1.cs:50-54
var account = ctx.Accounts
    .FirstOrDefault(a => a.Username == textBox12.Text.Trim());

bool loginOk = account is not null
               && BCrypt.Net.BCrypt.Verify(textBox2.Text, account.Password);
```

**Failure:** any exception (DB down, bad password format for a legacy plaintext row) → `catch` shows `Login error: {msg}` (`Form1.cs:70-74`) and the user stays on the screen. **On a fresh DB the seeded `admin` row holds plaintext `Admin@123` (`CreateDatabase.sql:167-168`), so `BCrypt.Verify` always fails → seeded admin can never log in (BUG-001).**

## 2. Register

`Form1.button1` (`Form1.cs:26-32`) → `Form2` → `button2_Click` (`Form2.cs:47-98`): empty check (`Form2.cs:51-55`), username regex `^[a-zA-Z]+$` (`Form2.cs:56`), password regex (start alpha, ≥1 digit, ≥1 special, ≥6 chars) (`Form2.cs:61`), duplicate check (`Form2.cs:72-76`), `BCrypt.HashPassword` (`Form2.cs:79`), `SaveChanges` (`Form2.cs:86`), then back to `Form1` (`Form2.cs:89-91`).
**Failure:** duplicate row between check and insert → `catch` shows raw `ex.Message` (`Form2.cs:93-97`). **No role is assigned — every account gets full rights (BUG-010); there is no approval step.**

## 3. Product add / edit / stock in / stock out

There is **no separate stock-in or stock-out screen**; quantity changes come from exactly three places:

| Flow | UI → handler → DB | Evidence |
|---|---|---|
| Add product | `addproduct.iconButton1` → `iconButton1_Click` → `ctx.Products.Add` + `SaveChanges` | `addproduct.cs:48-100`; wiring `addproduct.Designer.cs:196` |
| Overwrite stock (stock-in/out/price) | `stock.iconButton1` → `iconButton1_Click` → `product.Qty = Convert.ToInt32(textBox2.Text)` etc. | `stock.cs:65-92`; wiring `stock.Designer.cs:199` |
| Automatic stock-out on sale | `sell.btnSell` → `UpdateStockAfterSale` → `product.Qty -= quantity` | `sell.cs:214-238` |

```csharp
// stock.cs:88-92 — a full overwrite, not an increment; no negativity check
product.Qty    = Convert.ToInt32(textBox2.Text);
product.Price  = Convert.ToDecimal(textBox3.Text);   // cost price
product.Retail = Convert.ToDecimal(textBox1.Text);   // retail/selling price

ctx.SaveChanges();
```

Add-product validation is field-presence only (`addproduct.cs:53-80`) + duplicate name (`addproduct.cs:82-88`); **numeric/negative input is not validated** — `Convert.ToInt32("abc")` throws and is caught as `Error adding product: ...` (`addproduct.cs:95,111-115`). Duplicate insert between check and save is caught by `UQ_product_name` (`CreateDatabase.sql:63`) and surfaced as a raw EF message.
**Failure on stock screen:** product deleted between load and save → `Product not found.` (`stock.cs:81-86`); bad number → `catch` raw message (`stock.cs:97-101`).

## 4. Sale / invoice creation

```mermaid
flowchart TD
    A[User fills cart<br/>sell.cs:542-627] --> B[click Sell btnSell<br/>sell.cs:351]
    B --> C{customer name / cart non-empty<br/>sell.cs:355-368}
    C -->|no| V[warn + return]
    C --> D{same customer invoiced today?<br/>sell.cs:334-344}
    D -->|yes, user cancels| V
    D --> E[read cost prices profit input<br/>sell.cs:386-404]
    E --> F[invoiceId = MAX(id)+1<br/>sell.cs:406, 110-114]
    F --> G[GenerateInvoice → PDF<br/>sell.cs:411]
    G --> H[1 UpsertCustomer<br/>sell.cs:414]
    H --> I[2 InsertInvoice<br/>sell.cs:415]
    I --> J[3 InsertInvoiceDetails<br/>sell.cs:416]
    J --> K[4 UpdateStockAfterSale<br/>sell.cs:417]
    K --> L[print? sell.cs:420-427]
    L --> M[clear cart + reload<br/>sell.cs:430-436]
```

Steps (UI → handler → DB):

1. **Add to cart** — `iconButton2_Click` (`sell.cs:542`): validates presence (`sell.cs:544-549`), `qty ≤ cached textBox5` (`sell.cs:551-556`), `qty != 0` (`sell.cs:558-563`), `price != 0` (`sell.cs:565-570`); computes `total - total*discount/100` (`sell.cs:601-609`) and appends a grid row.
2. **Sell** — `btnSell_Click_1` (`sell.cs:351`).
3. **DB writes** (each with its own context):

```csharp
// sell.cs:413-417 — order matters, but there is NO wrapping transaction
// ── Save to DB (order matters: customer → invoice → details → stock) ──
UpsertCustomer();                                              // must exist before invoice FK
InsertInvoice(invoiceId, totalSale - totalPurchase, totalPurchase);
InsertInvoiceDetails(invoiceId);
UpdateStockAfterSale();
```

4. Stock deduction:

```csharp
// sell.cs:229-234
var product = ctx.Products.FirstOrDefault(p => p.Name == productName);
if (product is not null)
    product.Qty -= quantity;
}
ctx.SaveChanges();
```

**Failure:** each step has its own `SaveChanges`; an exception anywhere jumps to `catch` at `sell.cs:438-444` and shows `Error: {inner message}` — **already-committed earlier steps stay committed** (BUG-003). Stock can also go negative if another machine sold the same rows meanwhile (BUG-004).

## 5. Invoice edit (the only "return/correction" flow)

```mermaid
flowchart LR
    A[type invoice id in textBox10<br/>sell.cs:749] --> B[iconButton4 load<br/>sell.cs:749-786]
    B --> C[grid filled from invoicedetail<br/>sell.cs:766-776]
    C --> D[user edits rows<br/>sell.cs:690-745]
    D --> E[iconButton5 save<br/>sell.cs:817]
    E --> F[1 RestoreStockForInvoice<br/>sell.cs:826 → 795-815]
    F --> G[2 delete old details<br/>sell.cs:830-837]
    G --> H[3 insert new details + deduct stock<br/>sell.cs:840-867]
    H --> I[regenerate PDF<br/>sell.cs:869]
```

**What is NOT done:** `InsertInvoice` (header totals) and `UpsertCustomer` (customer `sale`/`credit`/`recieved`) are never called in this flow → after any edit, `invoice.sale/profit/purchase/receive/credit` and `customer.*` keep pre-edit values (BUG-006). Also stock restore and re-deduction happen in **two different contexts** (`sell.cs:826` vs `sell.cs:840`), so a crash between them leaves stock permanently inflated (BUG-009).

**Failure:** `catch` shows `ex.Message + ex.StackTrace` verbatim (`sell.cs:887-891`) — stack trace shown to the end user (BUG-018). Loading a non-existent id silently clears the grid and disables Sell with **no error message** (`sell.cs:751-779`).

**Return / credit note / invoice delete:** **does not exist.** No code path deletes an `invoice` row or reverses a completed sale outside the edit flow (grep across `*.cs` found no `Invoices.Remove`, no `RemoveRange` on `Invoices`). The DB cascade `FK_invoicedetail_invoice ON DELETE CASCADE` (`CreateDatabase.sql:147-148`) is therefore unused.

## 6. Payment (customer gives money)

```mermaid
flowchart LR
    A[Update Ledger screen<br/>upledger.cs] --> B[combo SelectedIndexChanged<br/>upledger.cs:180-183 → 161-178 shows credit]
    B --> C[enter amount textBox2]
    C --> D[iconButton1 Save Payment<br/>upledger.cs:111]
    D --> E[SaveCreditValues: read credit/recieved<br/>into fields _credit/_recieve<br/>upledger.cs:86-106, 122]
    E --> F[second context: reload customer<br/>upledger.cs:126-127]
    F --> G[customer.Credit = _credit - amount<br/>customer.Recieved = _recieve + amount<br/>upledger.cs:136-137]
    G --> H[SaveChanges upledger.cs:139]
```

**Only the `customer` row is touched** — `invoice.receive` / `invoice.credit` are never updated, so the invoice-based Ledger screen disagrees with the customer-based screen by exactly the paid amount (BUG-007).
**Failure:** empty amount → error box (`upledger.cs:113-118`); non-numeric/negative amount → `Convert.ToDouble` throws or is accepted (no `> 0` check, `upledger.cs:124`); no customer selected → `Find(null)` throws, swallowed as generic `Error updating data` (`upledger.cs:146-150`) with **no inner detail**.

## 7. Ledger / customer ledger / reports

| Screen | Data source | Totals logic | Evidence |
|---|---|---|---|
| Ledger (invoice level) | `ctx.Invoices` filtered by `CustomerName.StartsWith` | sums grid cells `receive` and `credit` in `double` | `Ledger.cs:32-47`, `Ledger.cs:69-84` |
| Customer Ledger | `ctx.Customers` filtered by `Cname.StartsWith` | sums `credit` and `recieved` in `double` | `overall.cs:25-46` |
| Products (stock value) | `ctx.Products` | `Σ qty*retail` and `Σ qty*price` in `double` | `UserControl2.cs:100-124` |
| Invoice list | `ctx.Invoices` ordered by `Date` desc, optional `Contains` search | none (no totals row) | `Invoice.cs:30-32`, `Invoice.cs:123-126` |

No screen filters by date, no screen exports to CSV/Excel, no print of reports (only the invoice PDF prints). Search runs **on every keystroke** with a fresh context (`Ledger.cs:14-17`, `overall.cs:55-58`, `UserControl2.cs:47`).

**Failure:** every one of these wraps everything in `try/catch` and shows `Error loading data: {msg}` (`Ledger.cs:62-66`, `overall.cs:48-52`, `UserControl2.cs:33-37`, `Invoice.cs:50-54`).

## 8. Printing

```mermaid
flowchart LR
    A[after sale or edit<br/>MessageBox Yes/No sell.cs:420-427, 871-878] --> B{Yes}
    B --> C[PrintInvoice sell.cs:449]
    C --> D{file exists?<br/>sell.cs:451}
    D -->|no| E[Invoice file not found sell.cs:453-455]
    D -->|yes| F[PdfDocument.Load sell.cs:460]
    F --> G[PrintDialog sell.cs:461-467]
    G -->|OK| H[printDocument.Print sell.cs:469-471]
    G -->|Cancel| I[end]
    F -->|printer/permission error| J[catch → Print error msg sell.cs:474-478]
```

Separate "preview": eye icon `iconButton6` → `GenerateInvoice` + `ShowPDFPreview` (`sell.cs:921-929`, `sell.cs:896-910`). Its tooltip claims "Complete Sale (F9/Enter)" (`sell.cs:29`) but no F9/Enter handler exists anywhere in `sell.cs` (grep `Keys\.|KeyDown|KeyPress` → no matches) — BUG-019.
Dead components: `printDocument1` / `printPreviewDialog1` are declared and configured (`sell.Designer.cs:739-740`, `sell.Designer.cs:668-676`) but never used by code.

## 9. Backup / restore

**Does not exist.** No backup code, no export, no `BACKUP DATABASE` in `CreateDatabase.sql`, no scheduled job. The only persistence besides the DB is the PDF folder (`sell.cs:121-124`), which is not referenced by any cleanup/rotation logic. Status: **absent** (requirement UNVERIFIED — see open questions).

## 10. Shutdown / logout

- Shell X button: `Form3_FormClosing` exists (`Form3.cs:146-163`) but is **never subscribed** (`Form3.Designer.cs:397` wires only `Load`) → the confirm dialog never appears; closing `Form3` fires `FormClosed → Application.Exit` wired at `Form1.cs:63`, so the app does exit (BUG-020 = dead code, not a hang).
- Logout: `Form3.cs:232-238` hides `Form3` and shows a **new** `Form1`, while the original `Form1` (the `Application.Run` main form, `Program.cs:56`) stays hidden forever → after logout, closing the visible login window leaves the process running with a hidden main form (BUG-011, Likely — needs a runtime check).
- `Form2` has the same dead `FormClosing` handler (`Form2.cs:28-40`, wiring absent at `Form2.Designer.cs:213` which subscribes only `Load`).
