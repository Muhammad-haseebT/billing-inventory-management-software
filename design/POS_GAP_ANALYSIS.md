# POS Gap Analysis (Industry Readiness)

## Current app summary
- Desktop WinForms app with login, dashboard, sell, stock, products, invoices, ledger, payments, customers.
- Uses SQL Server/EF Core, iTextSharp PDF, PdfiumViewer preview.
- Has audit fixes, responsive UI foundation, PDF viewer, performance and security tweaks.

## Standards comparison (high level)
- Payment data: app does not handle card data directly; still needs PCI scope review if card terminals are added.
- Tax/fiscal: no configurable tax engine, no fiscal receipt rules, no e-invoicing.
- Inventory: basic stock qty; no batch/expiry, FEFO, serials, transfers, stock takes.
- Customers: basic credit; no loyalty, statements, ageing, credit limits.
- Reporting: basic lists; no X/Z, tax by rate, tender reconciliation, exception reports.
- Security: good error handling and hashing; needs MFA, role permissions, audit logs.
- Backup: no automated backup/restore in app.
- Multi-store: single store only.
- Accessibility: not reviewed.

## Missing features for industry readiness
1. Configurable tax engine (rates, inclusive/exclusive, rounding, jurisdictions).
2. Batch/lot and expiry tracking with FEFO (pharmacy/grocery).
3. Serial numbers and IMEI tracking.
4. Returns, exchanges, voids with reason codes.
5. Discounts and promotions (line/basket, permissions).
6. Split tender and store credit.
7. Receipt templates (print/email/SMS, QR).
8. Thermal printer and cash drawer support.
9. Barcode scanning and PLU for weighed goods.
10. Customer statements, ageing, loyalty.
11. Supplier purchase orders and goods receiving.
12. Stock transfers and cycle counts.
13. Role-based permissions and audit logs.
14. Automated backup/restore and verification.
15. Licensing and activation.
16. Multi-store with GLN and reporting.
17. Localization (language, currency, date/number formats).
18. Offline mode with sync.

## Generic configuration plan
- Store profile: name, address, phone, tax ID, currency, locale, timezone.
- Tax rules: list of rates with name, rate, inclusive flag, scope.
- Units of measure: code, name, conversion factor.
- Product categories: hierarchy with parent.
- Receipt template: header, footer, fields, QR toggle.
- Industry module: retail, pharmacy, grocery.
- Feature flags: enable/disable modules.

## Recommended next steps
1. Add a configuration module (store profile + tax rules + units).
2. Add batch/expiry fields to products and stock.
3. Add role-based permissions and audit logs.
4. Add backup/restore with verification.
5. Add localization and multi-currency support.