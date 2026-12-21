# Improvement roadmap (research-based)

Phases. Each phase stays small and keeps `dotnet build` (0 errors) and `dotnet test` (29 pass).

## Phase 1 - Responsive UI foundation (start here)
- Set DPI mode, default font, and visual styles in `WinFormsApp2.csproj`.
- Use `AutoScaleMode.Font` consistently; avoid mixing with `Dpi`.
- Prefer `Dock`/`Anchor` and `TableLayoutPanel`/`FlowLayoutPanel` over fixed positions.
- Use `SystemColors`/`SystemFonts`; handle High Contrast.
- Note: native dark mode is not available in .NET 8.

## Phase 2 - Security hardening
- Keep EF Core parameterized queries (already used).
- Store secrets with DPAPI or Windows Credential Manager; never hardcode.
- Use Windows integrated auth where possible; `Encrypt=true`, `TrustServerCertificate=false` in production.
- Hash passwords with BCrypt (already used) or `PasswordHasher`; store salt and iterations.
- Generic error messages with error IDs (already used); central exception handlers (already used).
- Least-privilege DB roles; no `sysadmin`/`db_owner` for app runtime.

## Phase 3 - Performance and efficiency
- Use async DB calls (`OpenAsync`, `Execute...Async`) with cancellation tokens.
- Open connections late, dispose early; keep one canonical connection string.
- Cache read-mostly reference data in memory; invalidate on writes.
- Paginate at the DB (keyset preferred); use DataGridView virtual mode for large sets.
- Show shell first, then load data asynchronously; use ReadyToRun when publishing.

## Phase 4 - PDF capabilities
- Current app already generates and previews PDFs (iTextSharp + PdfiumViewer).
- View-only low cost: `PdfiumViewer.Updated` (fork maintenance risk).
- Viewer + form filling/annotations: DevExpress or Syncfusion (commercial; Syncfusion has Community License).
- Programmatic generation/manipulation: PDFsharp or iText (AGPL unless commercial license).
- "Edit anything" PDF editor needs custom UI around an SDK.

## Not in scope now
- Native dark mode (requires .NET 9/10).
- Trimming (not supported for WinForms).
- Changing `Services`, `Data`, `Models`, migrations, or `CreateDatabase.sql`.