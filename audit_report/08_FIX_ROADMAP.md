# 08_FIX_ROADMAP — WinFormsApp2

Ordered so that each phase is safe to run before the next. "Risk" = risk **of the change** (Low = trivial revert, High = touches money paths).

---

## Phase 0 — Safety / backup (do first, nothing else until done)

| # | Task | BUG IDs | Files touched | Risk | Depends on | How to test |
|---|---|---|---|---|---|---|
| 0.1 | Commit the current uncommitted work (`Data/`, `Models/`, `CreateDatabase.sql`, all modified forms are **untracked/modified** — `git status`) to a branch | — | none (git only) | Low | — | `git status` clean on a branch; nothing lost if a fix breaks |
| 0.2 | Add `appsettings.json` to `.gitignore`, add `appsettings.example.json` with `<REDACTED>` placeholder, **rotate the `sa` password** | BUG-002 | `.gitignore`, `appsettings.json`, new example file | Low | 0.1 | `git check-ignore appsettings.json` returns a rule; app still starts (`Program.cs:43-50`) |
| 0.3 | Take a full backup of DB `AP_Project` (`BACKUP DATABASE`) and a copy of `CreateDatabase.sql` | BUG-024 | none (ops) | Low | — | restore into a scratch DB and run the app against it |
| 0.4 | Establish a repeatable test fixture: scratch DB + seed, one script of manual test cases from `05_BUSINESS_LOGIC.md` traces | — | new `audit_report/` notes only | Low | 0.3 | each trace in 05 can be replayed manually |

## Phase 1 — Critical data bugs (money & stock correctness)

| # | Task | BUG IDs | Files touched | Risk | Depends on | How to test |
|---|---|---|---|---|---|---|
| 1.1 | Make the sale **one transaction**: single `AppDbContext`, `BeginTransaction()` around customer → invoice → details → stock; commit once | BUG-003, BUG-015 (part) | `sell.cs` (`btnSell_Click_1` ~351-445, helpers 243-322, 214-238) | **High** | 0.4 | force a failure at the details step (temporarily add a duplicate line) → verify **nothing** was committed |
| 1.2 | Re-validate stock inside the transaction (`UPDATE product SET qty = qty - @n WHERE id=@id AND qty >= @n` / `ExecuteUpdate`) + add `CHECK (qty >= 0)` migration | BUG-004, BUG-034 | `sell.cs:214-238`, `CreateDatabase.sql:58` (new migration script) | High | 1.1 | two sessions selling the last units → second gets a controlled "insufficient stock" message; DB rejects negative |
| 1.3 | Replace `MAX(id)+1` with a SQL `SEQUENCE` (or IDENTITY) for `invoice.id` | BUG-005 | `CreateDatabase.sql` (new), `sell.cs:110-114,406`, `Data/AppDbContext.cs:66`, `Models/Invoice.cs:16` | High | 0.3 | start two sales simultaneously → both succeed with unique ids |
| 1.4 | Fix invoice **edit**: recompute header (`sale/profit/purchase/receive/credit`) and reverse+reapply customer totals in the same transaction as the line/stock rewrite | BUG-006, BUG-009 | `sell.cs:817-892` (+ reuse `sell.cs:301-322`, `sell.cs:243-270`) | High | 1.1 | edit 5 → 2 units: `invoice.sale`, `customer.sale`, `customer.credit` and `product.qty` all equal to the values a fresh sale of 2 units would produce |
| 1.5 | Fix payment consistency: either (a) add `payment` table + allocate to invoices, or (b) derive `customer.credit` from `Σ invoice.credit − Σ payments` and stop storing it twice | BUG-007, BUG-017 | new table or `upledger.cs:111-151`, `Ledger.cs`, `overall.cs` | High | 1.4 (same invariants) | pay 400 on a 1000 invoice → Ledger and Customer Ledger both show 600 outstanding |
| 1.6 | Fix Orders grid value/header order (profit vs purchase) | BUG-008 | `Invoice.cs:37-47` (or `Invoice.Designer.cs:75`) | Low | — | invoice with sale 1000, purchase 600, profit 400 → columns read 600/400 correctly |
| 1.7 | Validate inputs: `int.TryParse` + `>0` for qty; discount `0..100`; `0 ≤ received ≤ total`; payment `>0` | BUG-012, BUG-013, BUG-017, BUG-026, BUG-041 | `sell.cs:542-627,716-745`, `addproduct.cs:48-116`, `stock.cs:65-102`, `upledger.cs:111-151` | Low | — | type `abc`, `-5`, `150%`, `received=9999` → each blocked with a clear message |
| 1.8 | Move `double` money to `decimal` end-to-end; decide rounding rule (e.g. `Math.Round(x, 2, MidpointRounding.AwayFromZero)` at line-total level) | BUG-014 | `sell.cs` (state `_sale/_profit`), `Ledger.cs:69-84`, `overall.cs:37-46`, `UserControl2.cs:100-124` | Medium | 1.1 | totals on screen == totals in DB for a 20-line cart with 33.33% discounts |

## Phase 2 — Security

| # | Task | BUG IDs | Files touched | Risk | Depends on | How to test |
|---|---|---|---|---|---|---|
| 2.1 | Remove hardcoded credentials; read connection string from env var / DPAPI-protected config; rotate `sa` and use a least-privilege login | BUG-002 | `appsettings.json`, `Program.cs:43-50`, `Data/AppDbContextFactory.cs:13-31` | Low | 0.2 | app starts with no password in any file; `git grep -i password` shows only placeholders |
| 2.2 | Fix seeded admin: store a BCrypt hash (or remove the seed and force registration) | BUG-001 | `CreateDatabase.sql:163-170` | Low | 0.3 | fresh DB → seeded account logs in (or app tells user to register) |
| 2.3 | Add `role` column + gate `upledger`, `stock`, `addproduct`, `sell` edit, and registration-approval | BUG-010 | `CreateDatabase.sql`, `Models/Account.cs`, `Data/AppDbContext.cs`, `Form3.cs`, each gated control | Medium | 2.2 | cashier account cannot open Update Ledger / overwrite stock |
| 2.4 | Login attempt limit + generic error text (no DB internals) | BUG-025, BUG-018 (part) | `Form1.cs:38-75` | Low | — | 5 failed attempts → lockout message; DB-down shows generic text |
| 2.5 | Stop showing stack traces; add file logging (`log.txt`) with error ids | BUG-018 | `Program.cs:17-39`, `sell.cs:889,441`, others | Low | — | trigger a PK error → dialog shows "Error ID …", full detail in log |

## Phase 3 — Cleanup (dead code, wiring, correctness of labels)

| # | Task | BUG IDs | Files touched | Risk | Depends on | How to test |
|---|---|---|---|---|---|---|
| 3.1 | Delete dead screens `dashboard.*`, `UserControl3.*` (and the ghost `ledger1` in `UserControl2`) | BUG-029, BUG-032 | `dashboard.cs/.Designer.cs/.resx`, `UserControl3.*`, `UserControl2.Designer.cs:251-258,266,351` | Low | — | solution builds; shell behaves identically; startup does one fewer query |
| 3.2 | Wire or remove dead handlers: `Form3_FormClosing`, `Form2_FormClosing`, `overall` Search button, `UserControl2` Search button, empty `iconButton6_*` in `Form3` | BUG-020, BUG-030, BUG-037 | `Form3.Designer.cs:397`, `Form2.Designer.cs:213`, `overall.Designer.cs:101`, `UserControl2.cs:40`, `Form3.cs:125-129,205-210` | Low | — | closing the shell asks for confirmation; Search buttons act |
| 3.3 | Remove unused print components (`printDocument1`, `printPreviewDialog1`) | BUG-036 | `sell.Designer.cs:739-740,668-676`, `sell.resx` | Low | — | build + print flow still works (PdfiumViewer path `sell.cs:449-479`) |
| 3.4 | Fix labels/typos: `Dicount(%)` → `Discount(%)`, add Retail label on Add Product, fix literal `\\n` in dialog, product combo `Qty > 0` | BUG-033, BUG-035, BUG-034 | `sell.Designer.cs:260`, `addproduct.Designer.cs`, `sell.cs:872,89` | Low | — | visual check |
| 3.5 | Fix Products grid headers (`SPORT/ISSUED TO/ISSUE DATE` → `RETAIL`/`COST`) | BUG-031 | `UserControl2.Designer.cs:286-320` | Low | — | headers match the values |
| 3.6 | Renumber `Form3` TabIndexes; pass username explicitly instead of `static Form1.f` | BUG-037, BUG-038 | `Form3.Designer.cs`, `Form3.cs:172`, `UserControl1.cs:32`, `Form1.cs:9-17` | Medium | — | status bar still shows the logged-in user after logout/login |

## Phase 4 — Improvements (only after 1-3)

| # | Task | BUG IDs | Files touched | Risk | Depends on | How to test |
|---|---|---|---|---|---|---|
| 4.1 | Date-range filters on Orders/Ledger/Customer Ledger + a period report | BUG-021 | `Invoice.cs`, `Ledger.cs`, `overall.cs` + Designers | Medium | 1.5 | filter March vs April → totals match a SQL spot check |
| 4.2 | Debounce search, make queries async, reuse one context per screen | BUG-022 | `overall.cs`, `Ledger.cs`, `UserControl2.cs`, `Data/DatabaseService.cs` | Medium | — | typing stays responsive with 10k rows (needs a seeded large DB) |
| 4.3 | Invoice preview vs sell button: correct tooltip, implement F9/Enter, disable buttons during save (re-entrancy guard) | BUG-016, BUG-019 | `sell.cs:29,351-445,921-929` | Low | 1.1 | double-clicking Sell produces exactly one invoice |
| 4.4 | Handle load-by-id failure with a message; add invoice **delete/return (credit note)** flow | BUG-023, BUG-028, BUG-039 | `sell.cs:749-786`, new flow + `CreateDatabase.sql` (line-id PK) | High | 1.1-1.4 | cancel a sale → stock, header, customer all reversed; duplicate product lines possible |
| 4.5 | Scheduled DB backup + documented restore; CSV/PDF export of reports; move company details to config | BUG-024, BUG-040 | ops + `appsettings.json`, `sell.cs:163-165` | Low | 0.3 | restore drill passes |
| 4.6 | Add indexes `invoice(customer_name)`, `invoice(date)`, `invoicedetail(cname)` | `04_DATABASE.md` M6 | `CreateDatabase.sql` (new migration) | Low | 0.3 | `SET STATISTICS PROFILE` shows index seek on the search screens |

---

## Recommendation: fix in place vs partial rewrite

**Recommendation: FIX IN PLACE, with one surgical rewrite of the sale/edit/payment write-paths.** Evidence:

1. **The data access layer is already sound and consistent** — explicit EF mappings (`Data/AppDbContext.cs:22-113`), a documented context-per-call pattern (`Data/DatabaseService.cs:8-15`), no raw SQL anywhere, and the original injection bugs are already fixed (comments `Form1.cs:36`, `Invoice.cs:107`, `Ledger.cs:21`). A rewrite would discard working, reviewed code.
2. **The problems are concentrated in ~4 methods**: `btnSell_Click_1` (`sell.cs:351-445`), the edit saver (`sell.cs:817-892`), `iconButton1_Click` in `upledger` (`upledger.cs:111-151`) and the `MAX(id)+1` helper (`sell.cs:110-114`). All four need the same treatment: one context + one transaction + input validation. That is a contained change, not a rewrite.
3. **A full rewrite would re-introduce risk**: the schema has undocumented semantics (typo column `recieved`, manually managed `invoice.id`, `discount FLOAT`, derived `customer.*` aggregates) that are only correctly understood today — see `04_DATABASE.md` §3.2-3.3. Any rewrite must first encode those invariants as tests (Phase 0.4).
4. **When a rewrite *would* be justified:** if the owner requires tax, multi-user roles, credit notes and date-range reporting (Phase 4.1/4.4), the current `sell` screen (933 lines, UI-state-driven money maths) becomes the bottleneck — in that case rewrite **only** `sell.cs` into a service (`SaleService.CreateAsync/SaleService.EditAsync`) with transactional tests, keeping `Data/`, `Models/` and all read-only screens as they are.

## Questions only the owner can answer

1. **Supplier/purchase side:** the app stores a cost price but has no supplier or purchase-entry entity. Is a supplier ledger/purchase bill module required? (Affects whether `invoice.purchase`/`profit` semantics change — `04_DATABASE.md` §3.3 C8.)
2. **Payments:** should a payment be tied to specific invoices (FIFO allocation), or is a single running customer balance enough? This decides fix 1.5a vs 1.5b — and whether `Ledger` and `Customer Ledger` must agree exactly.
3. **Returns/cancellations:** are credit notes required, and must stock go back automatically? (BUG-023.)
4. **Roles:** is this ever used by more than one trusted operator? If yes, BUG-010 (open registration, no roles) becomes Critical.
5. **Tax:** is any tax (GST/VAT) required on invoices? None exists today (`05_BUSINESS_LOGIC.md` §3).
6. **Invoice id semantics:** must invoice numbers be gap-free/sequential for accounting, or is uniqueness enough? (Decides SEQUENCE vs identity vs max+1-with-lock.)
7. **Duplicate-invoice policy:** should the same customer be invoiced twice a day (today: allowed after a warning, `sell.cs:334-344`)?
8. **Backup:** what is the required RPO/RTO for `AP_Project`? (BUG-024.)
9. **Historical prices:** when a product's cost changes, must *past* invoice profits stay fixed? Today the edit path re-reads live costs for the profit preview (`sell.cs:654-657`) — confirm desired behaviour.
10. **Seeded account:** is `admin` still needed, and what should its password policy be? (BUG-001, value `<REDACTED>`.)
