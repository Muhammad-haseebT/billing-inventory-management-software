1. Never run anything against database `AP_Project`. Tests only on `AP_Project_Test`, checked by parsing the connection string (`InitialCatalog` equals `AP_Project_Test`), never by text matching.
2. Never open or print `appsettings.json`, passwords, connection strings, env var values.
3. Git: local commits on the task branch only. No push, reset --hard, clean, history rewrite, force operations.
4. Money is `decimal`, rounding 2 places AwayFromZero, one context and one transaction per write operation, services never show MessageBox.
5. Never claim something works unless you ran it; mark the rest UNVERIFIED. Paste real command output in reports, not summaries.
6. New packages need a check on nuget.org: supports net8.0-windows and licence is MIT, Apache-2.0 or BSD. No AGPL/GPL/unknown. Anything else goes to the Ops Manager.
7. Stop and ask the Ops Manager before: touching the real database, deleting data or files outside the repo, adding a paid or copyleft dependency, changing the database engine.
8. Loop cap: max 3 build/test/fix loops per task. Budget: if a session is about to end, write the current state into `company\STATUS.md` so the next session continues.
9. Do not paste long code or logs in chat. Write files.

10. No skills, MCP servers or external agent packages are added without a Claude review and an OpenCode audit.
