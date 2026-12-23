# 10 — Integration Audit (`integrate/ui-phase1`)

- **Audit type:** read-only audit of the integration branch against `design/INTEGRATION_RESULT.md`
- **Branch:** `integrate/ui-phase1` (HEAD `6c0c700`)
- **Date:** 2026-12-21
- **Scope limits:** no files outside `audit_report/` were changed; no builds, tests, migrations or database connections were run by the auditor; `appsettings.json` was not opened. Build/test claims below are marked as reported by `design/INTEGRATION_RESULT.md`, not re-run here. GUI look and interaction are **UNVERIFIED** by the auditor.
- **Note:** `design/INTEGRATION_RESULT.md` was read and checked claim by claim. Minor documentation drift found is listed in section 1 and NEW-008.

---

## 1. Logic regression check

Commands run (read-only):

- `git diff --name-status fix/phase1 HEAD -- Services Data Models migrations CreateDatabase.sql WinFormsApp2.Tests`
  → only `A Services/DashboardService.cs`
- `git diff --stat fix/phase1 HEAD -- Services Data Models migrations`
  → `Services/DashboardService.cs | 193 +++...` — `1 file changed, 193 insertions(+)`
- `git diff --stat ui/redesign HEAD -- Services/DashboardService.cs`
  → `1 file changed, 29 insertions(+), 15 deletions(-)`

**Result:** no Phase 1 logic regression. Everything in `Services/`, `Data/`, `Models/`, `migrations/`, `CreateDatabase.sql` and `WinFormsApp2.Tests/` is byte-identical to `fix/phase1` except the allowed new file `Services/DashboardService.cs`.

### Differences outside `Services/` (and outside the allowed file)

- New root helper `AccountService.cs` (`Register`, `UsernameExists`; EF `SaveChanges` at `AccountService.cs:33`). It lives in the root namespace `WinFormsApp2`, not in `Services/`. Functional, but a layering deviation → **NEW-004**.
- `Services/DashboardService.cs` is not "kept unchanged from `ui/redesign`": it gained `LoadAsync(CancellationToken)` with `AsNoTracking` + `ToListAsync` (`Services/DashboardService.cs:61-193`; e.g. `:72,83,93,117,136,157`), and `Load()` (`:55-58`) now calls it synchronously. Still read-only (no `SaveChanges`, no `.Add(`, no `.Remove(`). This was required by Step 3 and is inside the rule-4 exception file → observation, **NEW-006**.

### Claim check against `design/INTEGRATION_RESULT.md`

| Claim | Audit result | Evidence |
|---|---|---|
| Rule 4: only `DashboardService.cs` changed in protected dirs (193 insertions) | **True** | `git diff --stat fix/phase1 HEAD -- Services Data Models migrations` |
| `DashboardService.cs` still read-only; `LoadAsync` uses `ToListAsync` | **True** | `Services/DashboardService.cs:61-193` |
| No form calls `SaveChanges` | **True** (register moved to root helper) | `AccountService.cs:33`; section 2 |
| Write flows call services; `_isSaving` guards for sale/edit/payment | **True** for sale/edit/payment; **not present** for addproduct/stock/register | section 3, NEW-002 |
| ValidationException messages shown; other errors get Error ID | **True** | section 4 |
| BUG-011 logout fixed | **True** for logout; same pattern remains in register flow | `Form3.cs:296-307`, `Form1.cs:113-121`; NEW-001 |
| BUG-020 shell-only close confirm | **True** | `Form3.cs:39`; no `Form2_FormClosing` anywhere |
| BUG-036 dead print components removed | **True** | `sell.Designer.cs` 14 deletions, `sell.resx` 30 deletions in `78e2fd8` |
| BUG-029/030/031/032/035/037 fixed by redesign | **True by code** (old search buttons hidden; COST column hidden; unique nav TabIndex 1–10) | e.g. `UserControl2.Designer.cs:173,369`, `Form3.Designer.cs` TabIndex lines |
| Async read-only screens + cancellation + 300 ms debounce | **True** | section 9 |
| Step 4 report wording `PdfDialog` | Inaccurate: it is `PrintDialog` (`sell.cs` print handler) | **NEW-008** |
| Report line refs for tab order (`Form1.cs:46-47`, `Form2.cs:43-44`) | Slight drift: actual `Form1.cs:47-48`; `Form2.cs:43-44` are `AccessibleName` lines (Form2 tab order is in `Form2.Designer.cs`) | **NEW-008** |
| Report `UserControl1.cs:79-155` | Actual async method starts at `UserControl1.cs:80` | **NEW-008** (minor) |

---

## 2. Forms never write to the database directly

Search scope: all `*.cs` outside `bin/`, `obj/`, `WinFormsApp2.Tests/`, excluding `*.Designer.cs`; DB-writing patterns `SaveChanges`, `.Add(`, `.Remove(`, `ExecuteSql`.

### `SaveChanges` — hits

| File:line | In a form/control? | Meaning |
|---|---|---|
| `AccountService.cs:33` | No (root helper) | `ctx.SaveChanges()` in `Register` — the only EF write outside `Services/` (**NEW-004**) |
| `Services/PaymentService.cs:92` | No | Payment insert |
| `Services/ProductService.cs:32,58` | No | Add product / update stock |
| `Services/SaleService.cs:123,211,245,286` | No | Sale create/edit/PDF path |

**No `SaveChanges` in any `Form*.cs`, `UserControl*.cs`, screen `.cs`, or `UI/Controls/*.cs`.** Confirmed.

### `.Add(` — hits (by file, count)

| File | Count | Classification |
|---|---|---|
| `AccountService.cs` | 1 | **DB write**: `ctx.Accounts.Add` (`AccountService.cs:28`, helper, not a form) |
| `sell.cs` | 19 | Non-DB: iTextSharp PDF objects (`sell.cs:277-289,324`), cart list `lines.Add` (`sell.cs:376`), grid `Rows.Add` |
| `UserControl1.cs` | 8 | Non-DB: `RowStyles.Add` (`UserControl1.cs:171,191`), chart points, grid rows, layout |
| `Form3.cs`, `Invoice.cs`, `Ledger.cs`, `overall.cs`, `stock.cs`, `upledger.cs`, `UserControl2.cs` | 1 each | Non-DB: UI collections (`Controls.Add`, `Rows.Add`, `Items.Add`) |
| `UI/Controls/CardPanel.cs` (4), `EmptyState.cs` (2), `InputHost.cs` (3), `Toast.cs` (2) | 11 | Non-DB: `Controls.Add` layout |

### `.Remove(` — hits

- **None** in forms, controls, or screen files (only `RemoveRange` inside `Services/`).

### `ExecuteSql` — hits

- **None** in forms/controls. (`ExecuteUpdate` is used only in `Services/SaleService.cs:206,313`.) Forms do not run raw SQL.

**Conclusion:** no form or control writes to the DB directly. One root helper (`AccountService.cs`) does; it must be reviewed for placement/transaction handling (NEW-004).

---

## 3. Call chains: form → service for each write path

Legend: **OK** = chain, validation, guard + `finally`, and error dialog checked. Line refs are from current HEAD.

### 3.1 Sale — `sell.cs:513` `btnSell_Click_1`

| Step | Evidence |
|---|---|
| Re-entrancy guard | `sell.cs:515` `if (_isSaving) return;` |
| Inline validation | customer: `sell.cs:520-525`; cart `TryReadCart`: `sell.cs:527` (`330-402`: qty > 0, price > 0, discount 0–100, stock check); received `TryReadReceived`: `sell.cs:528` (`404-433`) |
| Disable/save state | `sell.cs:530` `SetSaving(true)`; helper `sell.cs:441-451` |
| Service call | `sell.cs:539` `SaleService.CreateSale` |
| Service validation & transaction | `Services/SaleService.cs:53-55` (`ValidateCustomerName`, `ValidateAndNormalize`, `Money.Round`); Serializable tx `:57-58`; received rules `:66-71`; stock conditional update `:126` + `:306-326`; commit `:128`; rollback `:141-145` |
| PDF path after commit | `sell.cs:544-547` → `TrySaveInvoicePath` `sell.cs:453-462` → `SaleService.SaveInvoicePath` `Services/SaleService.cs:273-289` (own try/catch, `:284-290`) |
| Errors | `ValidationException`: `sell.cs:568-572` (own messages); `Exception`: `sell.cs:573-578` (`AppLog.Error` + `Error ID`, generic text) |
| `finally` | `sell.cs:579-582` `SetSaving(false)` |

**Status: OK.**

### 3.2 Edit invoice — `sell.cs:1013` `iconButton5_Click`

| Step | Evidence |
|---|---|
| Re-entrancy guard | `sell.cs:1015` `if (_isSaving) return;` |
| Inline validation | invoice id `sell.cs:1016-1024`; cart `:1030`; received `:1031` |
| Disable/save state | `sell.cs:1035` `SetSaving(true)` |
| Service call | `sell.cs:1038` `SaleService.UpdateSale` |
| Service validation & transaction | `Services/SaleService.cs:161-163` (validate customer/lines/received); Serializable tx `:165-166`; invoice exists `:169-172`; customer locked `:174-175`; total/received rules `:189-197`; restore stock/replace lines/header/customer `:203-245`; stock deduct `:248`,`:306-326`; commit `:250`; rollback `:263-267` |
| Errors | `ValidationException`: `sell.cs:1064-1068`; `Exception`: `sell.cs:1069-1074` (`AppLog` + `Error ID`) |
| `finally` | `sell.cs:1075-1078` `SetSaving(false)` |

Edit-load (read only) `sell.cs:949-1005`: validates id `:954-959`, "Invoice not found." `:966-971`, locks customer name `:979`, shows banner `:998-999`. **Status: OK.**

### 3.3 Payment — `upledger.cs:107` `iconButton1_Click`

| Step | Evidence |
|---|---|
| Re-entrancy guard | `upledger.cs:109` `if (_isSaving) return;` |
| Inline validation | customer/amount `upledger.cs:113-132`; ErrorProvider registered `:22-24` |
| Disable/save state | `upledger.cs:134-135` (`_isSaving = true`, button disabled) |
| Service call | `upledger.cs:138` `PaymentService.RecordPayment` |
| Service validation & transaction | `Services/PaymentService.cs:26-32` (customer name, amount > 0 rounded); Serializable tx `:34-35`; customer exists `:38-39`; overpayment rule `:52-54`; allocation mismatch `:83-85`; `SaveChanges`/commit `:91-93`; rollback `:103-107` |
| Errors | `ValidationException`: `upledger.cs:144-148`; `Exception`: `upledger.cs:149-154` (`AppLog` + `Error ID`) |
| `finally` | `upledger.cs:155-159` (resets flag and button) |

**Status: OK.**

### 3.4 Add product — `addproduct.cs:78` `iconButton1_Click`

| Step | Evidence |
|---|---|
| Re-entrancy guard | **MISSING** — no `_isSaving`, no button disable (class has no flag, `addproduct.cs:8-11`) → **NEW-002** |
| Inline validation | `addproduct.cs:82-124` (name, qty, prices, ErrorProvider `:19-23`) |
| Service call | `addproduct.cs:128` `ProductService.AddProduct` |
| Service validation & transaction | `Services/ProductService.cs:15` `ValidateProduct` (`:68-80`); tx `:17-18`; duplicate check `:21-22`; save `:24-32`; commit `:33`; rollback `:35-38` |
| Errors | `ValidationException`: `addproduct.cs:138-143`; `Exception`: `addproduct.cs:144-149` (`AppLog` + `Error ID`) |
| `finally` | **MISSING** |

**Status: chain/validation/error dialog OK; guard + `finally` MISSING (NEW-002).**

### 3.5 Stock update — `stock.cs:94` `iconButton1_Click`

| Step | Evidence |
|---|---|
| Re-entrancy guard | **MISSING** — no `_isSaving`, no button disable (`stock.cs:8-11`) → **NEW-002** |
| Inline validation | `stock.cs:98-122` (product selected, numeric fields, ErrorProvider `:18-22`) |
| Service call | `stock.cs:126` `ProductService.UpdateProduct` |
| Service validation & transaction | `Services/ProductService.cs:45` `ValidateProduct` (`:68-80`); tx `:47-48`; product exists `:51-52`; update `:54-56`; save/commit `:58-59`; rollback `:61-65` |
| Errors | `ValidationException`: `stock.cs:130-134`; `Exception`: `stock.cs:135-140` (`AppLog` + `Error ID`) |
| `finally` | **MISSING** |

**Status: chain/validation/error dialog OK; guard + `finally` MISSING (NEW-002).**

### 3.6 Other writes (for completeness)

- Register: `Form2.cs:116` → `AccountService.Register` (`AccountService.cs:18-36`); ValidationException not used; generic catch `Form2.cs:127-132` (Error ID). No re-entrancy guard (in NEW-002/004).
- No other DB write path in the app (checked all `SaveChanges` hits in section 2).

---

## 4. Raw error leaks in `MessageBox.Show`

Searched all `MessageBox.Show` calls and every `catch` in UI files.

| Location | Text shown | Raw error? |
|---|---|---|
| `addproduct.cs:140`, `stock.cs:132`, `upledger.cs:146`, `sell.cs:570`, `sell.cs:1066` | `ex.Message` from `catch (ValidationException ex)` | **No** — only our own `ValidationException` messages (thrown in `Services/Money.cs:6-9` and services with fixed text) |
| `Program.cs:66` | `InvalidOperationException.Message` | **Not today, but fragile**: only controlled startup messages exist today (`Program.cs:50-53`, `Data/SchemaCheck.cs:31-32,37-38`); the inner DB exception is only logged (`Program.cs:64-65`). Any future `InvalidOperationException` carrying DB detail would be shown → **NEW-007** (Low, future risk) |
| All generic catches (`Form1.cs:127,144`, `Form2.cs:127,162`, `addproduct.cs:144`, `stock.cs:83,135,169`, `upledger.cs:95,149,185`, `sell.cs:209,255,385,461,573,612,659,850,1001,1069`) | Fixed message + `Error ID` | **No** — verified no `ex.Message`/`ex.ToString` in these dialogs |
| `sell.cs:968` | Fixed `"Invoice not found."` | No |
| Logging only | `Services/AppLog.cs:38` writes `ex.ToString()` to `logs/app.log`; `AppLog.Error` returns only an 8-char id (`Services/AppLog.cs:18-23`) | Not a dialog |

**Result:** no raw exception text or stack trace in any dialog. One future-risk site (`Program.cs:66`) is listed as NEW-007.

---

## 5. Money as `double` / `float`

| Location | Type | Touches money? | Verdict |
|---|---|---|---|
| `Services/Money.cs:16-27` | `decimal` for `Round`, `LineTotal` | Yes | Correct |
| `Models/`, `Services/SaleService.cs`, `PaymentService.cs`, `ProductService.cs`, `DashboardService.cs` | `decimal` for all money fields/calcs | Yes | Correct |
| `UI/Controls/BarChart.cs:71-84` | `float` drawing geometry; `:81` casts a decimal ratio to `float` for bar height | Display only (bar height in pixels) | **Not accounting**; no money stored/computed |
| `UI/Controls/GradientPanel.cs:12` | `float Angle` | No | Drawing only |
| `tests/old_schema.sql:66` | SQL `FLOAT` | Old schema fixture | Test fixture only, unchanged from `fix/phase1` |
| `migrations/001_phase1.sql:58` | SQL comment about converting old `FLOAT` → `DECIMAL(5,2)` | Comment only | No `FLOAT` column in final schema |

**Result:** no `double`/`float` is used for stored or calculated money. The only cast (`BarChart.cs:81`) is a display geometry value derived from decimals.

---

## 6. Designer wiring

### Check A — every designer subscription has a method

Script over all `*.Designer.cs`: every `+= Method;` target was searched in the matching `.cs` and `.Designer.cs`.

- **Result: 0 missing/broken designer subscriptions.** Every wired handler in `Form1`, `Form2`, `Form3`, `Invoice`, `Ledger`, `overall`, `UserControl1`, `UserControl2`, `addproduct`, `sell`, `stock`, `upledger` designers exists.
- `FormClosing` is subscribed in code, not designer: `Form3.cs:39` → `Form3_FormClosing` (`Form3.cs:179`). Intended (BUG-020).
- No `Form2_FormClosing` subscription or method remains.

### Check B — handler methods in `.cs` that are never wired/called

Found by counting references across all `*.cs` (excluding `bin/`, `obj/`, tests):

| File:line | Method | Notes |
|---|---|---|
| `Form1.cs:76` | `pictureBox2_Click` | Empty; no `pictureBox2` control exists |
| `Form2.cs:79` | `pictureBox2_Click` | Empty; no `pictureBox2` control exists |
| `Form3.cs:125` | `label1_Click` | Empty, unwired |
| `Form3.cs:160` | `iconButton6_Click` | Empty, unwired |
| `Form3.cs:164` | `iconButton7_Click` | Minimize, unwired (duplicate of `_2`/`_1`) |
| `Form3.cs:169` | `iconButton6_Click_1` | **Calls `Application.Exit()`**, unwired — dead but dangerous duplicate |
| `Form3.cs:174` | `iconButton7_Click_1` | Minimize, unwired |
| `Form3.cs:270` | `stock1_Load` | Empty, unwired |
| `Form3.cs:274` | `iconButton6_Click_2` | Empty, unwired |
| `Invoice.cs:174` | `textBox1_TextChanged` | Empty, unwired; designer wires `textBox1_TextChanged_1` (`Invoice.Designer.cs:140`) |
| `UserControl2.cs:174` | `iconButton2_Click` | Empty, unwired; designer wires `iconButton2_Click_1` (`UserControl2.Designer.cs:190`) |
| `sell.cs:860` | `dataGridView1_CellStateChanged` | Empty, unwired |

False positives from the first pass (real callers in `Form3.cs`): `UserControl1.NotifyShown` (`Form3.cs:139`), `sell.TriggerCompleteSale` (`Form3.cs:244`).

→ **NEW-003** (Low, dead code; includes the unwired `Application.Exit` duplicate).

---

## 7. Control name check (`.cs` references vs matching designer)

- Method: extract identifier-like uses in each `.cs` and verify against the matching `.cs` of the designer fields plus locals; manual review of every non-designer hit.
- **Result: no dangling control references.**
- Four apparent non-designer names are local variables, not controls: `ToolTip toolTip` in `addproduct.cs:26`, `sell.cs:54`, `stock.cs:25`, `upledger.cs:31`.
- No `Controls.Find` / string-based control lookups anywhere in the UI.
- All inner `TextBox`/`ComboBox` fields referenced in `.cs` exist in the matching designer and are wrapped in `InputHost` (section 8).
- `Form3.cs` references `userControl11`, `sell1`, `invoice1`, `userControl21`, `addproduct1`, `stock1`, `ledger1`, `upledger1`, `overall1`, nav buttons: all exist in `Form3.Designer.cs` and are added to `panelContent`/`panel1` (`Form3.Designer.cs:604-660` and nav lines).

---

## 8. UI consistency (`UI/Theme.cs` helpers)

| Screen | `Theme.ApplyPage` | Grids → `Theme.StyleGrid` | Inputs via `InputHost` → `Theme.StyleInput` | Buttons via Theme button styles |
|---|---|---|---|---|
| `Form1` | n/a (Form; theme in designer/ctor) | none | yes | `StylePrimaryButton(button2)`, `StyleLinkButton(button1)` (`Form1.cs:25-26`) |
| `Form2` | n/a (Form) | none | yes | `StylePrimaryButton(button2)`, `StyleLinkButton(button1)` (`Form2.cs:23-24`) |
| **`Form3`** | n/a (Form) | none | none | **No `Theme.Style*Button`** — 10 sidebar `IconButton`s styled inline with Theme colors (`Form3.Designer.cs` nav blocks; `Form3.cs:84,116-121`; rounded border `Form3.cs:43-44`) |
| `sell` | yes (`sell.cs:24`) | 1/1 (`sell.cs:25`) | yes | primary/secondary/grid-link (`sell.cs:26-38`) |
| `Invoice` | yes (`Invoice.cs:19`) | 1/1 (`Invoice.cs:20`) | yes | secondary + grid-link (`Invoice.cs:22-23`) |
| `Ledger` | yes (`Ledger.cs:19`) | 1/1 (`Ledger.cs:20`) | yes | secondary + link (`Ledger.cs:21-22`) |
| `overall` | yes (`overall.cs:19`) | 1/1 (`overall.cs:20`) | yes | secondary + link (`overall.cs:21-22`) |
| `UserControl1` | yes (`UserControl1.cs:19`) | 2/2 (`UserControl1.cs:20-21`) | none on screen | primary + secondary + link (`UserControl1.cs:22-24`) |
| `UserControl2` | yes (`UserControl2.cs:18`) | 1/1 (`UserControl2.cs:19`) | yes | secondary + link (`UserControl2.cs:20-21`) |
| `addproduct` | yes (`addproduct.cs:15`) | none | yes | primary + secondary (`addproduct.cs:16-17`) |
| `stock` | yes (`stock.cs:15`) | none | yes | primary (`stock.cs:16`) |
| `upledger` | yes (`upledger.cs:18`) | none | yes | primary + secondary (`upledger.cs:19-20`) |

- **Grids:** all 7 designer `DataGridView`s are styled with `Theme.StyleGrid` (CrossRefs in table; 100%).
- **Inputs:** every `TextBox`/`ComboBox` in the designers is wrapped in `InputHost` (no raw inputs); `InputHost` calls `Theme.StyleInput` (`UI/Controls/InputHost.cs:67`). 100% coverage.
- **Buttons:** all screens use the Theme button helpers **except `Form3`'s sidebar navigation** (`IconButton` nav items styled inline). Not a visual bug in itself, but it does not use the shared helper.
- **Screens that do not use the Theme button helpers:** `Form3` (navigation only). No other screen gaps found.

---

## 9. Async / read-only screens

### Async usage

`async` appears only in read screens and the read-only dashboard service:

| File | Method | Evidence |
|---|---|---|
| `UserControl1.cs` | `LoadDashboardAsync` | `:80` |
| `UserControl2.cs` | `LoadProductsAsync` | `:101` |
| `Invoice.cs` | `LoadInvoicesAsync` | `:113` |
| `Ledger.cs` | `LoadCustomersAsync` | `:99` |
| `overall.cs` | `LoadReportAsync` | `:100` |
| `Services/DashboardService.cs` | `LoadAsync` | `:61` (`ToListAsync` / `AsNoTracking`) |

Write handlers are synchronous: `sell.cs:513` (`void btnSell_Click_1`), `sell.cs:1013` (`void iconButton5_Click`), `upledger.cs:107`, `addproduct.cs:78`, `stock.cs:94`, `Form2.cs` register button (`void`), `AccountService.Register` (sync). **No write path is async.**

### Cancellation, debounce, stale-result guard, wait cursor, search disable

| Screen | Debounce 300 ms | Cancel previous (`_loadCts`) | Version/token stale guard | Wait cursor + restore in `finally` | Search box disabled during load |
|---|---|---|---|---|---|
| `UserControl1` (Dashboard) | no (no search box) | `:82-86` | `:95` | `:89-90`, `:150-154` | no search box |
| `UserControl2` | `:86` | `:73-79` | `:119` | `:102-103`, `:149-154` | `:104`, `:153` |
| `Invoice` | `:97` | `:84-90` | `:130` | `:114-115`, `:165-170` | `:116`, `:169` |
| `Ledger` | `:83` | `:70-76` | `:124` | `:100-101`, `:156-161` | `:102`, `:160` |
| `overall` | `:83` | `:70-76` | `:117` | `:100-101`, `:148-153` | `:102`, `:152` |

- Refresh buttons reuse the same schedule/cancel path; no double load via click during a pending load (new load cancels the old one and the version guard drops stale results).
- `CancellationTokenSource` instances are **not disposed** → **NEW-005** (Low).
- `DashboardService.Load()` sync wrapper (`Services/DashboardService.cs:55-58`) is unused in the app → **NEW-006**.
- Step 3 fixes (wait cursor, cancel, stale guard, debounce, search disable) exist as claimed. Runtime behavior is **UNVERIFIED** by this read-only audit (not executed).

---

## 10. New problems

| ID | Severity | Path:line | Problem | Impact | Suggested fix | Confidence |
|---|---|---|---|---|---|---|
| **NEW-001** | **Medium** | `Form1.cs:78-84`; `Form2.cs:72-77`; `Form2.cs:122-125` | Register/back flow hides the original `Form1` (the `Application.Run` main form at `Program.cs:79`) and creates a **new** `Form1`. Closing that new `Form1` runs no exit handler; the hidden original `Form1`/`Form2` keep the process alive. Same class of defect as BUG-011, which was fixed only for logout. | After "Create account" → back/register → close login window, the app process can keep running with no visible window (holds resources/DB connections). | Reuse `Form1.f` instead of `new Form1()` (show the existing hidden form), or explicitly close the hidden forms; keep one exit path (`Form3.cs:296-307` pattern). | Confirmed by code (flow) |
| **NEW-002** | **Low** | `addproduct.cs:78-150`; `stock.cs:94-141`; `Form2.cs:88-132` | Add Product, Update Stock and Register handlers have **no `_isSaving` guard, no button disable and no `finally`**. Prompt B section 3 check requires the guard + `finally` on every write path. | Double click/Enter during a slow DB call can start a second sync write; AddProduct/Register second attempt surfaces a duplicate error dialog (unique constraint / `ProductService.cs:21-22`); UpdateProduct just repeats the same transaction. | Add `_isSaving` + disable/enable button in `finally`, mirroring `upledger.cs:107-160`. | Confirmed by code |
| **NEW-003** | **Low** | `Form3.cs:125,160-177,270,274`; `Form1.cs:76`; `Form2.cs:79`; `Invoice.cs:174`; `UserControl2.cs:174`; `sell.cs:860` | Dead/unwired event handlers left in UI files (list in section 6). Includes unwired `Form3.cs:169` `iconButton6_Click_1` that calls `Application.Exit()`. | Dead code noise; the unwired `Application.Exit()` duplicate is risky if someone wires it by mistake. | Delete the dead methods (keep wired `_3`/`_2` handlers). | Confirmed by code |
| **NEW-004** | **Low** | `AccountService.cs:12-16,18-36` | Registration data access lives in project root (`namespace WinFormsApp2`), not in `Services/`; duplicate check and insert are not in a transaction (`:21-25` then `:28-35`); `UsernameExists` (`:12`) is unused. | Layering break (UI namespace contains EF writes); two concurrent registrations with the same name hit the unique index and show a generic Error ID instead of "username exists"; dead method. | Move to `Services/` when rule 4 allows, wrap check+insert in a transaction (or catch unique violation), remove or use `UsernameExists`. | Confirmed by code |
| **NEW-005** | **Low** | `UserControl1.cs:83`; `UserControl2.cs:76`; `Invoice.cs:87`; `Ledger.cs:73`; `overall.cs:73` | `CancellationTokenSource` is replaced (`_loadCts = new ...`) and cancelled but never disposed. | Small managed resource/timer leak per search/refresh until GC; many rapid searches accumulate undisposed instances. | Dispose the previous CTS after its load completes, or reuse one CTS per screen and cancel/reset it. | Confirmed by code |
| **NEW-006** | **Low** | `Services/DashboardService.cs:55-58,61-193` | `LoadAsync`/`AsNoTracking`/`ToListAsync` were added (44 changed lines vs `ui/redesign`), and the sync `Load()` wrapper is now unused (app calls `LoadAsync`, `UserControl1.cs:94`). Still read-only. | Dead sync method; file no longer "kept as-is" from `ui/redesign` (allowed as the rule-4 exception, but undocumented in the audit trail except Step 3). | Document the deviation in `INTEGRATION_RESULT.md` (already partly noted) and remove `Load()` if no caller needs it. | Confirmed by code |
| **NEW-007** | **Low** | `Program.cs:61-68` (line `:66`) | Startup catch shows `InvalidOperationException.Message` directly. Today only fixed messages reach it (`Program.cs:50-53`, `Data/SchemaCheck.cs:31-32,37-38`); inner DB exception is logged (`Program.cs:64-65`). | Not a leak now, but any future `InvalidOperationException` with internal/DB detail would be shown to the user. | Catch the specific startup exception type(s) or show a fixed message + Error ID, logging `ex` only. | Likely (future risk) |
| **NEW-008** | **Low** | `design/INTEGRATION_RESULT.md` (Step 4 wording and line refs) | Report wording/reference drift: "PdfDialog" is actually `PrintDialog` (`sell.cs` print handler); tab-order refs `Form1.cs:46-47` / `Form2.cs:43-44` are actually `Form1.cs:47-48` and `Form2.cs:43-44` are `AccessibleName` lines (Form2 tab order is in `Form2.Designer.cs`); `UserControl1.cs:79-155` starts at `:80`. | Documentation accuracy only; no code impact. | Correct the wording/line refs in `design/INTEGRATION_RESULT.md`. | Confirmed by code |

---

## 11. Verdict: ready for real-database migration?

**Yes — with the caveats below.**

Reasons (evidence-based):

1. **No protected logic changed:** `git diff --name-status fix/phase1 HEAD -- Services Data Models migrations CreateDatabase.sql WinFormsApp2.Tests` shows only `A Services/DashboardService.cs`; the schema/migrations are identical to `fix/phase1`, so the real-DB migration procedure is unchanged.
2. **Write paths are service-based and transactional:** sale create/edit, payment, product add and stock update all validate, run inside service transactions with rollback, and show generic Error ID dialogs for unexpected failures (section 3). No form writes to the DB directly (section 2).
3. **No raw error leaks and no float/double money** (sections 4–5).
4. **No blocking regression found in integration code:** designer wiring has 0 broken subscriptions; control references resolve; read-only screens have cancellation/debounce/wait-cursor/stale guards.

Caveats before/after the migration:

- **NEW-001** (process can stay alive with no window after register/back flow) is a user-visible lifecycle bug and should be fixed before release; it does not corrupt DB data.
- **NEW-002** (missing guards on Add Product / Stock / Register) and **NEW-004** (registration helper placement/transaction) are quality/robustness issues; they do not change stored money or stock arithmetic.
- **Runtime and DB checks were not re-run by this read-only auditor.** The `dotnet build` success and 26/26 tests in `design/INTEGRATION_RESULT.md` are as reported by Prompt A. Real-DB migration execution and UI interaction remain **UNVERIFIED**.

### New problems per severity

| Severity | Count |
|---|---|
| High | 0 |
| Medium | 1 (NEW-001) |
| Low | 7 (NEW-002 … NEW-008) |
| **Total** | **8** |
