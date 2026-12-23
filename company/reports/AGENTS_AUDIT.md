# Agents Audit

## 1. Inventory
- Total files under .agents: 776.
- Size: 16 MB.
- .agents/*.ts: 7 agent files.
- .agents/types: 2 files (agent-definition.ts, tools.ts).
- .agents/skills: 151 folders (source unknown; copied during setup, no manifest recorded).
- .agents/mcp.json: 1 file.
- .agents/skills includes many binary font files and scripts.

## 2. mcp.json
Servers:
- playwright: command npx @playwright/mcp@latest. Access: browser automation, network. Token needed: no. Needed by company agents: no. Verdict: REMOVE (not used by agents; can be added later if needed).
- filesystem: command npx @modelcontextprotocol/server-filesystem . Access: project files. Token needed: no. Needed by company agents: no (agents use built-in file tools). Verdict: REMOVE.

## 3. Suspicious pattern search
- No hidden Unicode (zero-width/bidi) found.
- 162 files have very long lines (>500 chars), mostly binary font files and skill markdown.
- Notable hit: .agents/skills/brainstorming/scripts/server.cjs starts a local HTTP server and uses a token. Quote: "Per-session secret key... reachable by any local browser tab".
- Other hits are normal API/design documentation (POST, token) and are not instructions to ignore rules.
- No matches for git push, reset --hard, clean -fd, appsettings.json, curl/wget/powershell -enc, or hiding actions.

## 4. Skill relevance
Relevant to this project: C#/.NET, WinForms, SQL Server, testing, Git, security.
Recommended KEEP (max 15):
- brainstorming (remove its server.cjs or do not run it)
- test-driven-development
- systematic-debugging
- requesting-code-review
- frontend-design (for web later)
- docx
- pdf
- webapp-testing
- planning-with-files
- backend-patterns
- security review skill if present
- git-related skills if present
All other 136+ skills: REMOVE (web/mobile/marketing noise).

## 5. Agent tool restrictions vs blueprint
- lead.ts: tools include run_terminal_command and write_file; can spawn all agents. No git push restriction enforced by tools.
- dev-app.ts, dev-db.ts, ux.ts: can write and run shell. dev-db allowed to touch DB via shell.
- qa.ts: read-only on source but has write_file and run_terminal_command (can edit).
- reviewer.ts, security.ts: read-only but have run_terminal_command (can run destructive commands). Mismatch with blueprint.
- No agent explicitly restricted from AP_Project; guard is in code, not agent tools.

## 6. Verdict
USE AFTER REMOVING:
- Remove .agents/skills (or keep only the short KEEP list).
- Remove or disable .agents/mcp.json.
- Tighten qa/reviewer/security toolNames to read-only (remove write_file and run_terminal_command where possible).
- Keep .agents/*.ts and types.
UNVERIFIED: whether Freebuff enforces toolNames strictly at runtime.