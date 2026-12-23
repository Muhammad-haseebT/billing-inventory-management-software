# 07_UI_SCREENS — WinFormsApp2

Every screen was identified from its `*.Designer.cs` (controls) + `*.cs` (handlers) + event wiring grep. Status legend: ✅ wired, ⚠️ partial, ❌ dead/unwired.

---

## Screen inventory

| Screen (class) | Opened by | Purpose |
|---|---|---|
| `Form1` Login | app start (`Program.cs:56`), logout (`Form3.cs:235`), Register-back (`Form2.cs:90`) | authenticate |
| `Form2` Register | `Form1.cs:26-32` | create account |
| `Form3` Shell | after login (`Form1.cs:60-63`) | sidebar hosting all screens |
| `UserControl1` Dashboard | sidebar "Dashboard" (`Form3.cs:91-96`) | welcome |
| `UserControl2` Products | sidebar "Products" (`Form3.cs:98-107`) | product list + stock value |
| `Invoice` Orders | sidebar "Orders" (`Form3.cs:109-115`) | invoice list + open PDF |
| `sell` Sell | sidebar "Sell" (`Form3.cs:84-89`) | cart, sale, invoice edit |
| `addproduct` | sidebar "Add Product" (`Form3.cs:117-123`) | create product |
| `stock` | sidebar "Stock" (`Form3.cs:212-216`) | overwrite qty/prices |
| `Ledger` | sidebar "Ledger" (`Form3.cs:131-135,194-198`) | invoice-level totals |
| `upledger` | sidebar "Update Ledger" (`Form3.cs:218-223`) | record a payment |
| `overall` | sidebar "Customer Ledger" (`Form3.cs:225-230`) | customer credit/received |
| `dashboard` | **nowhere** | ❌ dead (`dashboard.cs`) |
| `UserControl3` | **nowhere** | ❌ dead, empty (`UserControl3.cs`) |

---

## 1. `Form1` — Login
- **Fields:** `textBox12` = Username, `textBox2` = Password (masked `*`, `Form1.cs:15`), eye toggle `iconPictureBox1` (`Form1.cs:96-110`).
- **Buttons:** `button2` "Login" → `button2_Click` (`Form1.cs:38`); `button1` "Register" → `Form2` (`Form1.cs:26-32`).
- **Labels:** "Login" / "Username" / "Password" / "Register if you dont have account" (`Form1.Designer.cs:85,97,121,163`).
- **Events:** `Load` → DB ping (`Form1.cs:77-94`); `KeyDown` Enter → login (`Form1.cs:112-118`, wired `Form1.Designer.cs:217`).
- **Missing validation:** no max length, no trimming of password, no attempt counter (BUG-025), DB error text shown (BUG-018).
- **Broken/unused:** `label3.Click` is wired to `label2_Click` (empty, `Form1.Designer.cs:123` → `Form1.cs:22`) — harmless but sloppy.

## 2. `Form2` — Register
- **Fields:** `textBox1` Username, `textBox2` Password (masked, `Form2.cs:15`), eye toggle.
- **Buttons:** `button2` "Register" → `button2_Click` (`Form2.cs:47`); `button1` "Login" → back to `Form1` (`Form2.cs:21-26`).
- **Validation:** username `^[a-zA-Z]+$` (`Form2.cs:56`), password policy (`Form2.cs:61`), duplicate check (`Form2.cs:72`).
- **Broken:** `Form2_FormClosing` never wired (`Form2.cs:28`, wiring absent) → BUG-020; no "confirm password" field; no email/role.

## 3. `Form3` — Shell
- **Sidebar buttons (all ✅ wired):** Dashboard(1), Products(2), Orders(3), Sell(4), Add Product(5), Stock(6), Ledger(7), Update Ledger(8), Customer Ledger(9), Logout(10) — texts at `Form3.Designer.cs:72-291`, wirings at `Form3.Designer.cs:75-294`.
- **Status bar:** built in code on `Load` — shows `Form1.f?.tb?.Text` and a 1-second clock (`Form3.cs:165-192`).
- **Buttons with empty handlers:** `iconButton6_Click`, `iconButton6_Click_2` (`Form3.cs:125-129,205-210`) — superseded by `iconButton6_Click_3`; harmless dead code.
- **Missing:** no refresh-on-navigate (data loaded only in each control's constructor); no confirmation on Logout (`Form3.cs:232-238`); `Form3_FormClosing` dead (BUG-020); duplicate `TabIndex = 7` (BUG-037).

## 4. `UserControl1` — Dashboard (welcome)
- **Elements:** `label1` "Welcome, …" filled from `Form1.f.tb` (`UserControl1.cs:28-42`), `labelSub` static subtitle (`UserControl1.Designer.cs:59`).
- **Missing:** no numbers/KPIs (no sales today, no low-stock alerts) — potential improvement.

## 5. `UserControl2` — Products
- **Fields:** `textBox1` search (filters on keystroke, `UserControl2.cs:47-88`), `textBox2` "Retail stock" total, `textBox3` "P stock" (cost) total (`UserControl2.Designer.cs:209,234`).
- **Buttons:** `iconButton1` "Search" ⚠️ handler **empty** (`UserControl2.cs:40`) → dead (BUG-030); `iconButton2` (icon) → reload ✅ (`UserControl2.cs:134-138`, wiring `UserControl2.Designer.cs:126`).
- **Grid:** 6 columns but only 4 values written; headers `ID, NAME, QTY, SPORT, ISSUED TO, ISSUE DATE` (`UserControl2.Designer.cs:286-320`) → retail shows under "SPORT" (BUG-031).
- **Broken:** hidden ghost `Ledger` instance (BUG-032); "No Record Found" pops a modal on every empty keystroke (`UserControl2.cs:70-74`) — annoying.

## 6. `Invoice` — Orders
- **Fields:** `textBox1` search by customer name (keystroke, `Invoice.cs:109-149`).
- **Buttons:** `iconButton1` refresh ✅ (`Invoice.cs:151-154`); grid `Column5` "view" button column ✅ opens stored PDF path or offers a file browser (`Invoice.cs:59-103`).
- **Grid columns:** `id, name, path, date, sale, Purchase, profit, recieved, Credit, view` (`Invoice.Designer.cs:75`).
- **Bugs on this screen:** profit/purchase values swapped under headers (BUG-008); no totals row (BUG-021); no date filter; `path` column exposes full filesystem paths to users (cosmetic).

## 7. `sell` — Sell / invoice edit (largest screen)
- **Top fields:** `textBox1` Customer Name, `label11` "by inv id" + `textBox10` invoice id (edit mode), `comboBox2` invoice type (`Estimated/Company/Proforma`, `sell.cs:60-66`), `comboBox1` product picker (qty>0 only, `sell.cs:89`).
- **Cart input fields:** `textBox2` Quantity, `textBox3` Retail (editable), `textBox4` Discount % (`"Dicount(%)"` typo in `sell.Designer.cs:260`), `textBox5` Stock (read display), `textBox6` PPrice (cost).
- **Buttons:** `iconButton1` refresh/clear ✅ (`sell.cs:524-538`); `iconButton2` add to cart ✅ (`sell.cs:542-627`); `iconButton3` save row edit ✅ (initially disabled, `sell.cs:44,716-745`); `iconButton4` load invoice by id ✅ (`sell.cs:749-786`); `iconButton5` save edited invoice ✅ (initially disabled, `sell.cs:49,817-892`); `iconButton6` ⚠️ tooltip says "Complete Sale (F9/Enter)" but only previews PDF (`sell.cs:29,921-929`) — BUG-019; `btnSell` "Sell" ✅ (`sell.cs:351-445`).
- **Grid:** `Name | qty | Retail | discount | TotalPrice | delete | edit` (`sell.Designer.cs:478`); Delete/Edit buttons handled by column index 5/6 (`sell.cs:693,699`); all other columns read-only (`sell.cs:68-76`).
- **Totals bar:** `label8` "Profit" (**value only in a tooltip**, `sell.cs:675`), `label10` "Recieved" + `textBox9`, `label9` "Total" + `textBox8` (disabled, shows Σ line totals — set at `sell.cs:674`).
- **Missing validation:** numeric parsing outside try (BUG-012), no discount range (BUG-013), no `received ≤ total` check (BUG-026), no F9/Enter (BUG-019), typo "Dicount(%)" (`sell.Designer.cs:260`), profit not visibly displayed (only hover tooltip).

## 8. `addproduct` — Add Product
- **Fields:** `textBox1` Product Name (label ✅), `textBox2` Quantity (label "Product QTY" ✅), `textBox3` Purchase Price (label "Product Price" ✅), `textBox4` Retail Price (**no label**, placeholder only — BUG-035; `addproduct.Designer.cs:80`, `addproduct.cs:18`).
- **Button:** `iconButton1` "ADD" ✅ (`addproduct.cs:48-116`).
- **Missing validation:** non-numeric/negative qty & prices (BUG-012); success message clears fields to empty (`addproduct.cs:106-109`) though they started as `"0"` (`addproduct.cs:20-22`) — inconsistent state after first add.

## 9. `stock` — Update Stock
- **Fields:** `comboBox1` product (loads all products, `stock.cs:45-60`, refresh on click `stock.cs:133-136`), `textBox2` New QTY, `textBox3` New PPrice, `textBox1` New Retail (`stock.cs:14-16`).
- **Button:** `iconButton1` "Update" ✅ (`stock.cs:65-102`).
- **Missing validation:** negative qty/price accepted (BUG-041); no "unsaved changes" warning; overwrite semantics (no increment/decrement mode) — users must know the current value (it is pre-filled, `stock.cs:109-124`).

## 10. `Ledger` — invoice-level ledger
- **Fields:** `textBox1` search (prefix match, keystroke, `Ledger.cs:14-17`), `textBox2` Received total (read-only), `textBox3` Credit total (read-only) (`Ledger.Designer.cs:121-155`).
- **Buttons:** `iconButton1` clear/reset ✅ (`Ledger.cs:90-94`).
- **Grid:** `Cname, INV_id, Sale, Recieved, Credit` (`Ledger.Designer.cs:207-232`) — 5 values, correctly mapped (`Ledger.cs:51-57`).
- **Issues:** totals diverge from Customer Ledger (BUG-007); sums use `double` (BUG-014); no date column/filter (BUG-021); no drill-down to the invoice.

## 11. `upledger` — Update Ledger (payment)
- **Fields:** `comboBox1` customer, `textBox2` amount received, `textBox1` outstanding credit (read-only display, `upledger.cs:17,24`).
- **Buttons:** `iconButton1` "Save Payment" ✅ (`upledger.cs:111-151`); `iconButton2` refresh customers ✅ (`upledger.cs:153-156`).
- **Missing validation:** amount sign/type (BUG-017); no "how much is outstanding vs this payment" confirmation; if the customer list is empty the ctor shows a modal `No data found` error (`upledger.cs:66-71`) — severity wrongly "Error".

## 12. `overall` — Customer Ledger
- **Fields:** `textBox1` search by name (prefix, keystroke, `overall.cs:55-58`), `textBox2` Total Credit, `textBox3` Total Received (computed `overall.cs:37-46`).
- **Buttons:** `iconButton1` "Search" ❌ **no click handler** (`overall.Designer.cs:82-102`) — BUG-030; `iconButton2` refresh ✅ (`overall.cs:60-64`).
- **Grid:** `cname, credit, recieved` (3 columns, 3 values — mapping OK, `overall.cs:40`).
- **Issues:** totals disagree with the Ledger screen (BUG-007); `sale` column is not shown at all (the `customer.sale` aggregate is invisible).

## 13. Dead screens
- `dashboard` (`dashboard.cs:13-24`) — would show "Welcome, {user}" but is never created; also dereferences `Form1.f.tb` without null check (`dashboard.cs:22`).
- `UserControl3` (`UserControl3.cs:13-19`) — completely empty control, never created.

## 14. Cross-screen validation summary

| Validation type | Present? | Where missing |
|---|---|---|
| Required-field checks | ✅ most screens (`Form1.cs:42`, `Form2.cs:51`, `sell.cs:355,544`, `addproduct.cs:53-80`) | `upledger` amount only checks emptiness (`upledger.cs:113`) |
| Numeric parsing | ❌ raw `Convert.*` everywhere | BUG-012/017 |
| Range checks (qty > 0, 0 ≤ discount ≤ 100, 0 ≤ received ≤ total) | ❌ | BUG-012/013/026 |
| Duplicate checks | ✅ username (`Form2.cs:72`), product name (`addproduct.cs:82`) | invoice id relies on PK (BUG-005) |
| Confirmation dialogs | ⚠️ exit confirm dead (BUG-020), duplicate-invoice warn dismissible (BUG-027), print prompt ✅ (`sell.cs:420`) | no confirm on stock overwrite or payment |
| Error surfacing | ❌ raw messages/stack traces | BUG-018 |
