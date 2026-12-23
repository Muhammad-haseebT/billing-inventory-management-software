# Product Requirements Document (PRD)

## Product
POS and inventory system for small shops.

## Target Users
- Shop owners and staff.
- Single-location or multi-location small retail businesses.

## Platforms
- Desktop (Windows first) and Web (browser).

## Core Features (Phase 1)
- Products: add, edit, delete, search, stock levels.
- Customers: add, edit, search, ledger.
- Sales: create invoice, apply discounts, print receipt.
- Stock: update quantity, purchase price, retail price.
- Reports: daily sales, low stock, customer ledger.

## Business Value
- Faster checkout.
- Accurate stock and cash tracking.
- Customer credit tracking.

## Edge Cases
- Empty database (new shop).
- Large product catalog (5k+ items).
- Offline desktop use.
- Concurrent edits on web.

## Definition of Done (DoD)
- Feature works on desktop and web.
- Unit and integration tests pass.
- No TODO placeholders.
- UI audit passes (no clipped text, overflow, or missing accessible names).
- Installer/package builds.