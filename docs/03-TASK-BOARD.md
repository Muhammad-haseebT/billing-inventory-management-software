# Task Board

## [DONE]
- Company infrastructure setup.
- AGENTS.md constitution.
- PRD and Architecture docs.
- Phase 1 domain and schema: EF Core data layer, services, migrations 001 and 002.
- Login and registration: BCrypt hashing, no SQL string concatenation.
- UI redesign: themed shell, empty and error states, keyboard shortcuts.
- Tests: xUnit integration tests, silent UI harness, seed tool.
- README.md with setup, database and licence notes. AGENTS.md points at D:\Buffy\prompts\master-prompt.md.
- `dotnet build WinFormsApp2.sln -c Release`: 0 errors, 0 warnings.
- `dotnet test WinFormsApp2.Tests`: 39 passed, 0 failed, against AP_Project_Test.
- `dotnet publish -c Release`: produced WinFormsApp2.exe.
- PR #1 merged into master (merge commit 9e95437).
- .NET 8 SDK installed for this user at C:\Users\mht34\.dotnet8.

## [IN PROGRESS]
- Executive Proposal & SRS document generation.

## [NEXT]
- Add release notes for the first merge to master.
- T1: Extract shared domain library (models + services) from WinForms app.
- T2: Add SQLite provider for desktop offline mode.
- T3: Create web API project with product/customer/invoice endpoints.
- T4: Build Blazor/React UI mirroring desktop screens.
- T5: Add license key validation.
- T6: Add installer project.
- T7: Write unit and integration tests.
- T8: Run Playwright UI verification.