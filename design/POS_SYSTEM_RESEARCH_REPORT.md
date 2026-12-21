# POS System Research Report (Local Shops)

## 1. Architecture
- Desktop app with a service layer for DB transactions, PDF, printing, and backup.
- Use SQLite for local storage. Do not share the DB file over a network.
- For multiple tills, use one server till plus client tills over LAN.
- Save sales locally first, then sync when online.

## 2. Core Features
- Fast checkout with barcode or keyboard lookup.
- Stock tracking with movement history.
- Customer credit and payment tracking.
- Invoices and receipts.
- Reports for sales, profit, and inventory.

## 3. Data Safety
- Use append-only stock movements.
- Use gap-free invoice numbers in one transaction.
- Store money in minor units (cents).
- Back up with SQLite backup API or VACUUM INTO.
- Verify backups with integrity_check.

## 4. PDF and Printing
- Generate PDFs with a real typesetter (Typst) for stable output.
- Bundle fonts with the app.
- Print receipts to thermal printers.

## 5. Licensing and Anti-Piracy
- Use signed license tokens with a public key in the app.
- Bind the license to a machine fingerprint.
- Keep a short offline grace period.
- Store secrets with DPAPI or similar.

## 6. Security
- Run the app as a standard user.
- Use least-privilege DB accounts.
- Keep audit logs for voids, refunds, price changes, and logins.
- Protect backup files from tampering.

## 7. UI and UX
- Use 4 to 5 top tabs only.
- Use keyboard shortcuts for cashier actions.
- Keep focus inside the active panel.
- Design clear exception flows for voids and returns.

## 8. Backup and Restore
- Back up at end of day.
- Keep rolling snapshots.
- Store one copy off the POS machine.
- Test restore on a clean device.

## 9. Open Items
- Confirm local tax and fiscal rules.
- Confirm payment terminal and printer models.
- Measure backup and restore times.