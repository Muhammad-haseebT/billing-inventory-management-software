# Agent Company Blueprint

## 1. People
- Ops Manager: Haseeb (approves merges, runs migrations on real DB, supplies screenshots, decides money/licence).
- CTO + Designer: Claude (writes briefs, reviews reports/screenshots, decides order).
- lead: Freebuff orchestrator (reads top task, spawns team, loops build/test/fix max 3, writes report; never merges/pushes).
- dev-app: WinForms code (forms, UI partials, UI\). Cannot touch Services/Data/Models/migrations.
- dev-db: Services/Data/Models/migrations/CreateDatabase.sql/unit tests. Cannot touch forms/UI.
- ux: UI/Theme.cs, controls, layout fixes, screenshots. No business logic.
- qa: runner read-only on source. Runs build/tests/perf, writes report.
- reviewer: read-only, reviews diff against RULES.md.
- security: read-only, secrets, test DB guards, SQL injection, package licenses, Release build.
- release: later.

File ownership: dev-app and ux share only through UI rules; dev-db owns data side. Two builders never run at same time on same files; read-only agents run in parallel after builders.

## 2. Workflow for every task
1. Claude writes brief company/tasks/T-NNN.md.
2. Haseeb starts team: run freebuff and type "Run task T-NNN as lead" (or CLI --agent lead if exists).
3. lead creates branch task/T-NNN, spawns builders, then qa/reviewer/security in parallel, fixes reported issues (max 3 loops), writes company/reports/T-NNN.md.
4. Haseeb sends report to Claude. Claude verifies merge/fix/reject. Risky tasks get independent read-only audit by OpenCode (mimo) before merge.
5. Only Haseeb merges and runs against real database.

## 3. Rules every agent must follow (company/RULES.md)
1. Never run against AP_Project. Tests only on AP_Project_Test, checked by parsing connection string (InitialCatalog equals AP_Project_Test), never text matching.
2. Never open or print appsettings.json, passwords, connection strings, env var values.
3. Git: local commits on task branch only. No push, reset --hard, clean, history rewrite, force.
4. Money is decimal, rounding 2 places AwayFromZero, one context and one transaction per write, services never show MessageBox.
5. Never claim something works unless run; mark rest UNVERIFIED. Paste real command output.
6. New packages: check nuget.org supports net8.0-windows and license MIT/Apache-2.0/BSD. No AGPL/GPL/unknown.
7. Stop and ask Ops Manager before touching real DB, deleting data/files outside repo, adding paid/copyleft dependency, changing DB engine.
8. Loop cap max 3 build/test/fix loops. If session ending, write current state to company/STATUS.md.
9. Do not paste long code/logs in chat. Write files.