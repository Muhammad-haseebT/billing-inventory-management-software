from docx import Document
from docx.shared import Pt, Inches
from docx.enum.text import WD_ALIGN_PARAGRAPH

doc = Document()

# Title
title = doc.add_paragraph()
title.alignment = WD_ALIGN_PARAGRAPH.CENTER
run = title.add_run("Executive Proposal and Software Requirements Specification")
run.bold = True
run.font.size = Pt(20)

subtitle = doc.add_paragraph()
subtitle.alignment = WD_ALIGN_PARAGRAPH.CENTER
subtitle.add_run("POS and Inventory System for Small Shops")

doc.add_page_break()

# Table of contents placeholder
doc.add_heading("Table of Contents", level=1)
doc.add_paragraph("1. Executive Summary")
doc.add_paragraph("2. Product Overview")
doc.add_paragraph("3. Functional Requirements")
doc.add_paragraph("4. Non-Functional Requirements")
doc.add_paragraph("5. Architecture")
doc.add_paragraph("6. Delivery Plan")

doc.add_page_break()

doc.add_heading("1. Executive Summary", level=1)
doc.add_paragraph(
    "This proposal outlines a POS and inventory system for small shops, "
    "delivered as both a desktop application and a web application. "
    "It supports products, customers, sales, stock, and ledger tracking."
)

doc.add_heading("2. Product Overview", level=1)
doc.add_paragraph("Target users: shop owners and staff.")
doc.add_paragraph("Platforms: Desktop (Windows) and Web.")
doc.add_paragraph("License model: one-time license, no user accounts in v1.")

doc.add_heading("3. Functional Requirements", level=1)
table = doc.add_table(rows=1, cols=2)
table.style = "Table Grid"
hdr = table.rows[0].cells
hdr[0].text = "ID"
hdr[1].text = "Requirement"
reqs = [
    ("FR-1", "Manage products (add, edit, delete, search)."),
    ("FR-2", "Manage customers and ledger."),
    ("FR-3", "Create sales invoices and print receipts."),
    ("FR-4", "Update stock quantities and prices."),
    ("FR-5", "Generate daily sales and low-stock reports."),
]
for rid, text in reqs:
    row = table.add_row().cells
    row[0].text = rid
    row[1].text = text

doc.add_heading("4. Non-Functional Requirements", level=1)
doc.add_paragraph("Performance: handle 5,000+ products without UI lag.")
doc.add_paragraph("Offline: desktop works without network.")
doc.add_paragraph("Usability: accessible names and keyboard navigation.")

doc.add_heading("5. Architecture", level=1)
doc.add_paragraph("Stack: .NET 8, EF Core 8, SQLite (desktop), SQL Server (web).")
doc.add_paragraph("Layers: Data, Services, UI.")

doc.add_heading("6. Delivery Plan", level=1)
doc.add_paragraph("Phase 1: shared domain library and desktop parity.")
doc.add_paragraph("Phase 2: web API and UI.")
doc.add_paragraph("Phase 3: license validation and packaging.")

doc.save("docs/deliverables/Executive_Proposal_and_SRS.docx")
print("Saved docx")
