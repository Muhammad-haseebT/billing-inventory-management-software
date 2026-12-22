# Capabilities Note

- Freebuff CLI 0.2.39 on win32 x64.
- Custom agents are TypeScript files in .agents/*.ts, importing types from .agents/types/agent-definition.ts.
- Freebuff loads .agents from cwd, parent, and home.
- No `init` command in CLI; types fetched from GitHub template.
- CLI does not expose running a custom agent by id from command line in this version (no --agent flag seen). Manual alternative: start freebuff in project and ask it to run the agent by id, or run via SDK.
- Tool names available: read_files, code_search, glob, list_directory, run_terminal_command, spawn_agents, write_file, str_replace, write_todos, etc.
- Read-only restriction is by omitting write tools in toolNames.
- Spawning subagents supported via spawnableAgents field.
- Models: use strings like deepseek/deepseek-v4-flash.
- UNVERIFIED: whether Freebuff auto-discovers .agents without trust prompt; --trust-agents flag exists for CI.
## Tool restrictions update (T-002)
- reviewer and security: read-only tools only (no terminal/write/edit).
- qa: terminal only, no write/edit.
- Builders: write + terminal, instructions forbid dangerous git/db commands.
- Lead writes diff/checks files before spawning reviewer/security.
- UNVERIFIED: whether Freebuff enforces toolNames at runtime (could not test).
